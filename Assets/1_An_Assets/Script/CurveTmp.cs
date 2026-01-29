using DG.Tweening;
 
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
/// <summary> Adapted from TMPro examples and extras provided by Unity </summary>
[ExecuteAlways]
public class CurveTmp : MonoBehaviour
{
    [SerializeField]
    private TMP_Text text;

    [Tooltip("Use Bounds based on RectTransform (true) or TextBounds (false).")]
    public bool dependOnRectBound = true;
    public AnimationCurve vertexCurve;
    public float yCurveScaling = 100f;
    
    [Tooltip("Radial character alignment")]
    [Range(-2, 4)]
    public int radialAlignment = 4;

    private bool isForceUpdatingMesh;

    [Header("Bounce Settings")]
    [Range(0f, 1f)]
    public float progress = 0f;
    [Tooltip("High bounce characters")]
    public float bounceHeight = 10f;
    [Tooltip("Extra delay between characters")]
    public float delayPerChar = 0.5f;
    [Tooltip("Extra delay between lines")]
    public float delayPerLine = 0.2f;
    [Tooltip("Bounce progress curve: X = time, Y = height offset factor")]
    public AnimationCurve bounceProgressCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [Tooltip("X = normalized time of bounce, Y = scale factor between min-max")]
    public AnimationCurve bounceScaleCurve = new AnimationCurve(
        new Keyframe(0f, 0f),
        new Keyframe(0.5f, 1f),
        new Keyframe(1f, 0f)
    );
    public Vector2 scaleRange = new Vector2(1f, 1.3f);
    public AnimationCurve bounceCurve = AnimationCurve.Linear(0, 0, 1, 1);
    private void Reset()
    {
    }

    void Awake()
    {
        if (!text) text = gameObject.GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        progress = 0f;
        WarpText();
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(ReactToTextChanged);

        if (autoBounceAnimation)
        {
            PlayBounceAnimation(bounceDuration, isLoop);
        }
    }

    private void OnDisable()
    {
        TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(ReactToTextChanged);
        text.ForceMeshUpdate();
    }

    //private void OnDidApplyAnimationProperties()
    //{
    //    WarpText();
    //}

#if UNITY_EDITOR
    private void OnDestroy()
    {
        UnityEditor.SceneManagement.PrefabStage.prefabStageOpened -= PrefabStageOpened;
    }

    private void PrefabStageOpened(UnityEditor.SceneManagement.PrefabStage prefabStage)
    {
        WarpText();
    }

    private void OnValidate()
    {
        WarpText();
    }
#endif

    private void ReactToTextChanged(UnityEngine.Object obj)
    {
        TMP_Text tmpText = obj as TMP_Text;
        if (tmpText && text && tmpText == text && !isForceUpdatingMesh)
            WarpText();
    }

    /// <summary> Method to curve text along a Unity animation curve. </summary>
    private void WarpText()
    {
        if (!text) return;
        isForceUpdatingMesh = true;

        text.havePropertiesChanged = true;
        text.ForceMeshUpdate();

        TMP_TextInfo textInfo = text.textInfo;
        if (textInfo == null || textInfo.characterCount == 0) return;

        float boundsMinX, boundsMaxX;
        if (dependOnRectBound)
        {
            var textRect = text.rectTransform.rect;
            boundsMinX = textRect.min.x;
            boundsMaxX = textRect.max.x;
        }
        else
        {
            boundsMinX = text.bounds.min.x;
            boundsMaxX = text.bounds.max.x;
        }

        // Group characters by line
        Dictionary<int, List<int>> lineToCharIndices = new Dictionary<int, List<int>>();
        int totalChar = textInfo.characterCount;
        for (int i = 0; i < totalChar; i++)
        {
            if (!textInfo.characterInfo[i].isVisible) continue;
            int line = textInfo.characterInfo[i].lineNumber;
            if (!lineToCharIndices.ContainsKey(line))
                lineToCharIndices[line] = new List<int>();
            lineToCharIndices[line].Add(i);
        }

        for (int i = 0; i < totalChar; i++)
        {
            if (!textInfo.characterInfo[i].isVisible) continue;

            int line = textInfo.characterInfo[i].lineNumber;
            int indexInLine = lineToCharIndices[line].IndexOf(i);
            float lineDelay = line * delayPerLine;
            float totalDuration = delayPerChar * (lineToCharIndices[line].Count - 1) + 1f;
            float t = progress * (totalDuration + lineDelay);
            float perCharProgress = Mathf.Clamp01(t - (indexInLine * delayPerChar + lineDelay));

            int vertexIndex = textInfo.characterInfo[i].vertexIndex;
            int materialIndex = textInfo.characterInfo[i].materialReferenceIndex;
            Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;

            Vector3 offsetToMidBaseline = new Vector2(
                (vertices[vertexIndex + 0].x + vertices[vertexIndex + 2].x) / 2,
                textInfo.characterInfo[i].baseLine);

            for (int j = 0; j < 4; j++)
                vertices[vertexIndex + j] -= offsetToMidBaseline;

            // --- CURVE ---
            float x0 = (offsetToMidBaseline.x - boundsMinX) / (boundsMaxX - boundsMinX);
            float x1 = x0 + Mathf.Pow(10, -radialAlignment);
            float y0 = vertexCurve.Evaluate(x0) * yCurveScaling;
            float y1 = vertexCurve.Evaluate(x1) * yCurveScaling;

            Vector3 tangent = new Vector3(x1 * (boundsMaxX - boundsMinX) + boundsMinX, y1) -
                              new Vector3(offsetToMidBaseline.x, y0);
            float angle = Vector3.SignedAngle(Vector3.right, tangent.normalized, Vector3.forward);

            Matrix4x4 curveMatrix = Matrix4x4.TRS(new Vector3(0, y0, 0), Quaternion.Euler(0, 0, angle), Vector3.one);

            for (int j = 0; j < 4; j++)
                vertices[vertexIndex + j] = curveMatrix.MultiplyPoint3x4(vertices[vertexIndex + j]);

            // --- BOUNCE OFFSET ---
            float bounceOffsetY = bounceProgressCurve.Evaluate(perCharProgress) * bounceHeight;
            Vector3 normal = new Vector3(-tangent.y, tangent.x, 0).normalized;
            Vector3 bounceOffset = normal * bounceOffsetY;

            // --- SCALE CHAR ---
            float scaleFactor = Mathf.Lerp(scaleRange.x, scaleRange.y, bounceScaleCurve.Evaluate(perCharProgress));
            Matrix4x4 bounceMatrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * scaleFactor);

            for (int j = 0; j < 4; j++)
            {
                vertices[vertexIndex + j] = bounceMatrix.MultiplyPoint3x4(vertices[vertexIndex + j]);
                vertices[vertexIndex + j] += bounceOffset;
            }

            for (int j = 0; j < 4; j++)
                vertices[vertexIndex + j] += offsetToMidBaseline;
        }

        if (textInfo.meshInfo != null)
        {
            for (int i = 0; i < textInfo.meshInfo.Length; i++)
            {
                if (textInfo.meshInfo[i].mesh != null && textInfo.meshInfo[i].mesh.vertices != null)
                {
                    textInfo.meshInfo[i].mesh.vertices = textInfo.meshInfo[i].vertices;
                    text.UpdateGeometry(textInfo.meshInfo[i].mesh, i);
                }
            }
        }

        isForceUpdatingMesh = false;
    }


    public void ForceWrapText()
    {
        WarpText();
    }
    private Sequence _seq;
     
    public void PlayBounceAnimation(float duration = 1.2f, bool isLoop = false)
    {
        if (text == null) return;
        TMP_TextInfo textInfo = text.textInfo;
        if (textInfo == null) return;
        progress = 0f;
        _seq?.Kill();
        _seq = DOTween.Sequence();
        _seq.Append(DOTween.To(() => progress, v => {
            progress = v;
            WarpText();
        }, 1f, duration).SetEase(bounceCurve));
        if (isLoop)
        {
            _seq.SetLoops(-1, LoopType.Restart);
        }
        _seq.OnStepComplete(() => {
            progress = 0f;
        });
    }
     
    public void StopBounceAnimation()
    {
        _seq?.Kill();
    }
    [Space(10)]
    [SerializeField] private bool autoBounceAnimation = false;
    [SerializeField] private float bounceDuration = 1.2f;
    [SerializeField] private bool isLoop = true;
}