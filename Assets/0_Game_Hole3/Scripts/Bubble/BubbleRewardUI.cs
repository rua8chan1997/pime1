using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;
using Falcon.Modules.Events.DailyMission.Runtime;
namespace Hole_Master_3.Scripts.Bubble
{
     

    public class BubbleRewardUI : MonoBehaviour
    {
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform contentRectTransform;
        [SerializeField] private RectTransform backgroundRectTransform;
        [SerializeField] private Image handleImage;
        [SerializeField] private RewardUI rewardUIPrefab;
        [SerializeField] private PlusMono plusUIPrefab;
        [SerializeField] private TextMeshProUGUI descriptionTmp;
        [Space(10)]
        [SerializeField] private Padding padding;
        [SerializeField] private Vector2 cellSize;
        [SerializeField] private Vector2 spacing;
        [SerializeField] private Padding textSpacing;
        [SerializeField] private int maxItemPerRow = 3;
        [Space(10)]
        [SerializeField] private bool hasPlus = false;
        private UIPool<RewardUI> rewardUIPool;
        private UIPool<PlusMono> plusUIPool;
        public RectTransform RectTransform => rectTransform;
        public CanvasGroup CanvasGroup => canvasGroup;
        private void Awake()
        {
            rewardUIPool = new UIPool<RewardUI>(rewardUIPrefab, contentRectTransform);
            plusUIPool = new UIPool<PlusMono>(plusUIPrefab, contentRectTransform);
        }
         
        public void Init(BubbleRewardData data, BubbleInfo info)
        {
            SetupHandle(info);
            SetupContent(info);
        }

        private void SetupHandle(BubbleInfo info)
        {
            handleImage.sprite = info.handleSprite;
            handleImage.rectTransform.anchoredPosition = info.handleAnchorPosition;
            handleImage.rectTransform.sizeDelta = new Vector2(info.handleSprite.texture.width, info.handleSprite.texture.height);
        }

        private void SetupContent(BubbleInfo info)
        {
            contentRectTransform.anchoredPosition = info.contentAnchorPosition;
            contentRectTransform.pivot = info.contentPivot;

            backgroundRectTransform.anchoredPosition = info.contentAnchorPosition;
            backgroundRectTransform.pivot = info.contentPivot;
        }

        private void CalculateGridDimensions(int itemCount, out int rowCount, out int columnCount, out float gridWidth, out float gridHeight)
        {
            if (itemCount > 0)
            {
                rowCount = Mathf.CeilToInt((float)itemCount / maxItemPerRow);
                columnCount = Mathf.Min(maxItemPerRow, itemCount);
                gridWidth = columnCount * cellSize.x + (columnCount - 1) * spacing.x;
                gridHeight = rowCount * cellSize.y + (rowCount - 1) * spacing.y;
            }
            else
            {
                rowCount = 0;
                columnCount = 0;
                gridWidth = 0;
                gridHeight = 0;
            }
        }

        private void CalculateContentDimensions(BubbleRewardData data, int rowCount, int columnCount, float gridWidth, float gridHeight, 
            out float contentWidth, out float contentHeight, out float textWidth, out float textHeight)
        {
            contentWidth = gridWidth + padding.left + padding.right;
            contentHeight = gridHeight + padding.top + padding.bottom;
            textWidth = 0f;
            textHeight = 0f;
            
            if (data.textInfo != null && !string.IsNullOrEmpty(data.textInfo.text))
            {
                textWidth = data.textInfo.sizeDelta.x;
                textHeight = data.textInfo.sizeDelta.y;
                
                switch (data.textInfo.textPosition)
                {
                    case BubbleTextPosition.Top:
                        contentWidth = Mathf.Max(contentWidth, textWidth + padding.left + padding.right);
                        contentHeight += textHeight + (rowCount == 0 ? 0f : textSpacing.top);
                        break;
                    case BubbleTextPosition.Bottom:
                        contentWidth = Mathf.Max(contentWidth, textWidth + padding.left + padding.right);
                        contentHeight += textHeight + (rowCount == 0 ? 0f : textSpacing.bottom);
                        break;
                    case BubbleTextPosition.Left:
                        contentWidth += textWidth + (columnCount == 0 ? 0f : textSpacing.left);
                        contentHeight = Mathf.Max(contentHeight, textHeight + padding.top + padding.bottom);
                        break;
                    case BubbleTextPosition.Right:
                        contentWidth += textWidth + (columnCount == 0 ? 0f : textSpacing.right);
                        contentHeight = Mathf.Max(contentHeight, textHeight + padding.top + padding.bottom);
                        break;
                }
            }
        }

        private void CalculateGridOffset(BubbleTextInfo textInfo, float contentWidth, float contentHeight, float gridWidth, float gridHeight, 
            float textWidth, float textHeight, out float gridOffsetX, out float gridOffsetY)
        {
            gridOffsetX = padding.left;
            gridOffsetY = padding.top;
            
            if (textInfo != null && !string.IsNullOrEmpty(textInfo.text))
            {
                switch (textInfo.textPosition)
                {
                    case BubbleTextPosition.Top:
                        gridOffsetY += textHeight + textSpacing.top;
                        gridOffsetX = (contentWidth - gridWidth) * 0.5f;
                        break;
                    case BubbleTextPosition.Bottom:
                        gridOffsetX = (contentWidth - gridWidth) * 0.5f;
                        gridOffsetY = (contentHeight - gridHeight - textHeight - textSpacing.bottom) * 0.5f;
                        break;
                    case BubbleTextPosition.Left:
                        gridOffsetX += textWidth + textSpacing.left;
                        gridOffsetY = (contentHeight - gridHeight) * 0.5f;
                        break;
                    case BubbleTextPosition.Right:
                        gridOffsetX = padding.left;
                        gridOffsetY = (contentHeight - gridHeight) * 0.5f;
                        break;
                }
            }
            else
            {
                gridOffsetX = (contentWidth - gridWidth) * 0.5f;
                gridOffsetY = (contentHeight - gridHeight) * 0.5f;
            }
        }

        private void CalculateLastRowCentering(int itemCount, int rowCount, out bool centerLastRow, out int lastRowItemCount)
        {
            bool needsCentering = itemCount > maxItemPerRow;
            lastRowItemCount = itemCount % maxItemPerRow;
            if (lastRowItemCount == 0) lastRowItemCount = maxItemPerRow;
            centerLastRow = needsCentering && lastRowItemCount < maxItemPerRow;
        }


        private void SetupRewardUITransform(RewardUI rewardUI, int index, int rowCount, float gridOffsetX, float gridOffsetY, 
            float gridWidth, bool centerLastRow, int lastRowItemCount)
        {
            rewardUI.Rect.anchorMin = new Vector2(0, 1);
            rewardUI.Rect.anchorMax = new Vector2(0, 1);
            
            int row = index / maxItemPerRow;
            int col = index % maxItemPerRow;
            
            float xPos = CalculateItemXPosition(col, row, rowCount, gridOffsetX, gridWidth, centerLastRow, lastRowItemCount);
            float yPos = -(gridOffsetY + row * (cellSize.y + spacing.y) + cellSize.y * 0.5f);
            
            rewardUI.Rect.anchoredPosition = new Vector2(xPos, yPos);
            rewardUI.Rect.sizeDelta = cellSize;
        }

        private float CalculateItemXPosition(int col, int row, int rowCount, float gridOffsetX, float gridWidth, bool centerLastRow, int lastRowItemCount)
        {
            float xPos = gridOffsetX + col * (cellSize.x + spacing.x) + cellSize.x * 0.5f;
            
            if (centerLastRow && row == rowCount - 1)
            {
                float lastRowWidth = lastRowItemCount * cellSize.x + (lastRowItemCount - 1) * spacing.x;
                float lastRowOffset = (gridWidth - lastRowWidth) * 0.5f;
                xPos = gridOffsetX + lastRowOffset + col * (cellSize.x + spacing.x) + cellSize.x * 0.5f;
            }
            
            return xPos;
        }

        private void SetupDescriptionText(BubbleTextInfo textInfo, float contentWidth, float contentHeight, float textWidth, float textHeight)
        {
            if (textInfo != null && !string.IsNullOrEmpty(textInfo.text) && descriptionTmp != null)
            {
                descriptionTmp.gameObject.SetActive(true);
                descriptionTmp.text = textInfo.text;
                
                descriptionTmp.rectTransform.anchorMin = new Vector2(0, 1);
                descriptionTmp.rectTransform.anchorMax = new Vector2(0, 1);
                descriptionTmp.rectTransform.sizeDelta = textInfo.sizeDelta;
                
                Vector2 textPosition = CalculateTextPosition(textInfo.textPosition, contentWidth, contentHeight, textWidth, textHeight);
                descriptionTmp.rectTransform.anchoredPosition = textPosition;
            }
            else if (descriptionTmp != null)
            {
                descriptionTmp.gameObject.SetActive(false);
            }
        }

        private Vector2 CalculateTextPosition(BubbleTextPosition textPosition, float contentWidth, float contentHeight, float textWidth, float textHeight)
        {
            float textXPos = 0;
            float textYPos = 0;
            
            switch (textPosition)
            {
                case BubbleTextPosition.Top:
                    textXPos = contentWidth * 0.5f;
                    textYPos = -(padding.top + textHeight * 0.5f);
                    break;
                case BubbleTextPosition.Bottom:
                    textXPos = contentWidth * 0.5f;
                    textYPos = -(contentHeight - padding.bottom - textHeight * 0.5f);
                    break;
                case BubbleTextPosition.Left:
                    textXPos = padding.left + textWidth * 0.5f;
                    textYPos = -contentHeight * 0.5f;
                    break;
                case BubbleTextPosition.Right:
                    textXPos = contentWidth - padding.right - textWidth * 0.5f;
                    textYPos = -contentHeight * 0.5f;
                    break;
            }
            
            return new Vector2(textXPos, textYPos);
        }

        private void SpawnPlusSigns(int itemCount, int rowCount, float gridOffsetX, float gridOffsetY, float gridWidth, bool centerLastRow, int lastRowItemCount)
        {
            plusUIPool.DespawnAll();
            
            for (int i = 0; i < itemCount - 1; i++)
            {
                int currentRow = i / maxItemPerRow;
                int nextRow = (i + 1) / maxItemPerRow;
                
                if (currentRow == nextRow)
                {
                    SpawnPlusSign(i, currentRow, rowCount, gridOffsetX, gridOffsetY, gridWidth, centerLastRow, lastRowItemCount);
                }
            }
        }

        private void SpawnPlusSign(int index, int row, int rowCount, float gridOffsetX, float gridOffsetY, float gridWidth, bool centerLastRow, int lastRowItemCount)
        {
            int col = index % maxItemPerRow;
            
            float xPos = gridOffsetX + col * (cellSize.x + spacing.x) + cellSize.x + spacing.x * 0.5f;
            
            if (centerLastRow && row == rowCount - 1)
            {
                float lastRowWidth = lastRowItemCount * cellSize.x + (lastRowItemCount - 1) * spacing.x;
                float lastRowOffset = (gridWidth - lastRowWidth) * 0.5f;
                xPos = gridOffsetX + lastRowOffset + col * (cellSize.x + spacing.x) + cellSize.x + spacing.x * 0.5f;
            }
            
            float yPos = -(gridOffsetY + row * (cellSize.y + spacing.y) + cellSize.y * 0.5f);
            
            PlusMono plusUI = plusUIPool.Spawn();
            plusUI.Rect.anchorMin = new Vector2(0, 1);
            plusUI.Rect.anchorMax = new Vector2(0, 1);
            plusUI.Rect.anchoredPosition = new Vector2(xPos, yPos);
        }
#if UNITY_EDITOR
    [SerializeField] private BubbleRewardData data;
    [SerializeField] private BubbleInfo info;
     
    public void Test()
    {
        Init(data, info);
    }
#endif
    }
    [Serializable]
    public class Padding
    {
        public float left;  
        public float right;
        public float top;
        public float bottom;
    }
   
}