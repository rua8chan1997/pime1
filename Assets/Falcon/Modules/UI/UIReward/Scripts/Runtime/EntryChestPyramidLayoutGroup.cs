using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Pyramid Layout Group for Unity UI (centered on parent's RectTransform pivot).
/// Rows follow counts 1, 2, 4, 8, ...
/// A natural "cone" look is achieved by:
///  - constant base spacing horizontally (no per-row flare),
///  - per-column vertical arch (outer columns rise/fall),
///  - optional horizontal easing to gently fan rows from the center.
/// </summary>
[AddComponentMenu("Layout/Pyramid Layout Group")]
public class EntryChestPyramidLayoutGroup : LayoutGroup
{
    [Header("Pyramid Settings")]
    public float rowSpacing = 100f;
    [Tooltip("Base horizontal spacing between neighbors in every row.")]
    public float baseColumnSpacing = 100f;
    [Tooltip("If true, rows stack upward from the first row; if false, downward.")]
    public bool growUpwards = true;

    [Header("Curve & Easing")]
    [Tooltip("Extra vertical offset per column from the row's center to form a gentle arch.")]
    public float archPerColumn = 15f; // Increased for more curve

    [Tooltip("Exponent for the vertical arch intensity: 1 = linear, 2 = quadratic, etc.")]
    [Min(1f)] public float archExponent = 2f; // Increased for more curve

    [Tooltip("How much the vertical arch grows per higher row (0 = constant across rows).")]
    public float archPerRowFactor = 0.2f;

    [Tooltip("Horizontal easing exponent: 1 = evenly spaced; >1 pushes outer columns slightly further for a pleasing fan.")]
    [Min(1f)] public float xEasingExponent = 1.25f;

    public override void CalculateLayoutInputHorizontal()
    {
        base.CalculateLayoutInputHorizontal();
        SetLayoutInputForAxis(rectTransform.rect.width, rectTransform.rect.width, -1, 0);
    }

    public override void CalculateLayoutInputVertical()
    {
        SetLayoutInputForAxis(rectTransform.rect.height, rectTransform.rect.height, -1, 1);
    }

    public override void SetLayoutHorizontal() { PositionChildren(); }
    public override void SetLayoutVertical() { PositionChildren(); }

    protected override void OnEnable()
    {
        base.OnEnable();
        MarkDirty();
    }

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        MarkDirty();
    }
#endif

    protected override void OnTransformChildrenChanged()
    {
        MarkDirty();
    }

    private void PositionChildren()
    {
        var rChildren = rectChildren;
        int n = rChildren.Count;
        if (n == 0) return;

        // Build rows
        var rows = new System.Collections.Generic.List<int>();

        // Special case for 5 items: 2 on bottom, 3 on top
        if (n == 5)
        {
            rows.Add(2);
            rows.Add(3);
        }
        else if (n == 8)
        {
            rows.Add(1);
            rows.Add(3);
            rows.Add(4);
        }
        else if (n == 9)
        {
            rows.Add(1);
            rows.Add(4);
            rows.Add(4);
        }
        // Cases 2, 3, 4 are a single horizontal row
        else if (n > 1 && n <= 4)
        {
            rows.Add(n);
        }
        else // Pyramid layout for other cases
        {
            int remaining = n;
            int rowSize = 1;
            while (remaining > 0)
            {
                int use = Mathf.Min(rowSize, remaining);
                rows.Add(use);
                remaining -= use;
                rowSize = Mathf.Min(rowSize * 2, Mathf.Max(1, remaining));
            }
        }

        var rt = rectTransform;
        Vector2 origin = new Vector2(
            (0.5f - rt.pivot.x) * rt.rect.width,
            (0.5f - rt.pivot.y) * rt.rect.height
        );

        float yDirection = growUpwards ? 1f : -1f;
        float totalHeight = (rows.Count - 1) * rowSpacing;
        float baseY = -totalHeight * 0.5f; // first row visually at bottom center

        int childIndex = 0;
        for (int r = 0; r < rows.Count; r++)
        {
            int countInRow = rows[r];
            float y = baseY + yDirection * (r * rowSpacing);

            if (countInRow == 1)
            {
                RectTransform c = rChildren[childIndex++];
                PlaceChild(c, origin.x, origin.y + y);
            }
            else
            {
                float centerIndex = (countInRow - 1) * 0.5f;
                for (int j = 0; j < countInRow; j++)
                {
                    float k = j - centerIndex;                  // symmetric index around center
                    float sign = Mathf.Sign(k);
                    float ak = Mathf.Abs(k);

                    // Horizontal easing: remap linear column index to eased spread in [-centerIndex, +centerIndex]
                    float eased = centerIndex > 0f ? Mathf.Pow(ak / centerIndex, xEasingExponent) * centerIndex : 0f;
                    float x = (sign * eased) * baseColumnSpacing;

                    // Vertical arch: push outer columns slightly up/down to form a curve
                    float archScale = 1f + archPerRowFactor * r;
                    float arch = Mathf.Pow(ak, archExponent) * archPerColumn * archScale;
                    float yArch = y - yDirection * arch; // Use subtraction to create an upward arch

                    RectTransform c = rChildren[childIndex++];
                    PlaceChild(c, origin.x + x, origin.y + yArch);
                }
            }
        }
    }

    private void PlaceChild(RectTransform child, float x, float y)
    {
        float px = x + (padding.left - padding.right) * 0.5f;
        float py = y + (padding.bottom - padding.top) * 0.5f;

        child.anchorMin = child.anchorMax = new Vector2(0.5f, 0.5f);
        child.anchoredPosition = new Vector2(px, py);
        child.localRotation = Quaternion.identity;
    }

    private void MarkDirty()
    {
        if (!IsActive()) return;
        LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(EntryChestPyramidLayoutGroup))]
public class PyramidLayoutGroupEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var t = (EntryChestPyramidLayoutGroup)target;
        EditorGUI.BeginChangeCheck();

        EditorGUILayout.LabelField("Pyramid Settings", EditorStyles.boldLabel);
        t.rowSpacing = EditorGUILayout.FloatField(new GUIContent("Row Spacing"), t.rowSpacing);
        t.baseColumnSpacing = EditorGUILayout.FloatField(new GUIContent("Base Column Spacing"), t.baseColumnSpacing);
        t.growUpwards = EditorGUILayout.Toggle(new GUIContent("Grow Upwards"), t.growUpwards);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Curve & Easing", EditorStyles.boldLabel);
        t.archPerColumn = EditorGUILayout.FloatField(new GUIContent("Arch Per Column"), t.archPerColumn);
        t.archExponent = EditorGUILayout.FloatField(new GUIContent("Arch Exponent"), t.archExponent);
        t.archPerRowFactor = EditorGUILayout.FloatField(new GUIContent("Arch Per Row Factor"), t.archPerRowFactor);
        t.xEasingExponent = EditorGUILayout.FloatField(new GUIContent("X Easing Exponent"), t.xEasingExponent);

        if (EditorGUI.EndChangeCheck())
        {
            EditorUtility.SetDirty(t);
            t.SendMessage("MarkDirty", SendMessageOptions.DontRequireReceiver);
        }

        EditorGUILayout.HelpBox(
            "Constant base spacing; optional horizontal easing (fan) and vertical arch per column create a natural cone without per-row flare.",
            MessageType.Info);
    }
}
#endif