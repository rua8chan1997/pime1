using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class FlexibleGridLayoutGroup : GridLayoutGroup
{
    [SerializeField] private bool centerAlign = false;
#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        if (constraint == Constraint.Flexible)
        {
            Debug.LogWarning("FlexibleGridLayoutGroup không hỗ trợ Constraint.Flexible. Hãy chọn FixedColumnCount hoặc FixedRowCount.", this);
        }
    }
#endif
    public override void SetLayoutHorizontal()
    {
        base.SetLayoutHorizontal();
        AdjustLayout();
    }

    public override void SetLayoutVertical()
    {
        base.SetLayoutVertical();
        AdjustLayout();
    }

    private void AdjustLayout()
    {
        List<RectTransform> activeChildren = new List<RectTransform>();

        // Chỉ lấy các child đang active
        foreach (Transform child in transform)
        {
            if (child.gameObject.activeSelf)
            {
                activeChildren.Add(child as RectTransform);
            }
        }

        if (activeChildren.Count == 0) return;

        int columnCount = constraint == Constraint.FixedColumnCount ? constraintCount : Mathf.CeilToInt((float)activeChildren.Count / constraintCount);
        int rowCount = constraint == Constraint.FixedRowCount ? constraintCount : Mathf.CeilToInt((float)activeChildren.Count / constraintCount);

        if (centerAlign)
        {
            CenterAlignGrid(activeChildren, columnCount, rowCount);
        }
    }

    private void CenterAlignGrid(List<RectTransform> activeChildren, int columnCount, int rowCount)
    {
        int totalChildren = activeChildren.Count;
        int lastRowCount = totalChildren % columnCount;
        if (lastRowCount == 0 || rowCount == 1) return; // Không cần căn giữa nếu hàng cuối đủ cột

        float emptySpace = (columnCount - lastRowCount) * (cellSize.x + spacing.x) * 0.5f;

        // Xác định hướng căn chỉnh dựa trên startCorner
        bool isLeftAligned = startCorner == Corner.UpperLeft || startCorner == Corner.LowerLeft;

        for (int i = totalChildren - lastRowCount; i < totalChildren; i++)
        {
            RectTransform child = activeChildren[i];
            Vector3 pos = child.anchoredPosition;

            // Căn chỉnh dựa trên góc bắt đầu
            pos.x += isLeftAligned ? emptySpace : -emptySpace;

            child.anchoredPosition = pos;
        }
    }
}
