using UnityEngine;
using UnityEngine.UI;

namespace Game.Utilities
{
    public static class UIExtension
    {
        public static Canvas GetRootCanvas(this RectTransform rectTransform)
        {
            Canvas canvas = rectTransform.GetComponentInParent<Canvas>();
 
            if (canvas) return canvas.rootCanvas;
            return null;
        }
        
        public static float GetVerticalNormalizedPosition(this ScrollRect scrollRect, RectTransform item, float offset = 0f)
        {
            // Đảm bảo các tham chiếu không phải null
            if (scrollRect == null || scrollRect.content == null || item == null)
                return 0f;

            return scrollRect.GetVerticalNormalizedPosition(item.localPosition.y + offset);
        }

        public static float GetVerticalNormalizedPosition(this ScrollRect scrollRect, float localYPosition)
        {
            // Đảm bảo các tham chiếu không phải null
            if (scrollRect == null || scrollRect.content == null )
                return 0f;

            // Lấy viewport của ScrollRect
            RectTransform viewport = scrollRect.viewport;
        
            // Tính toán vị trí của đối tượng trong không gian của nội dung
            float itemPositionY = localYPosition;

            // Tính toán độ chênh lệch của nội dung so với viewport
            float contentHeight = scrollRect.content.rect.height;
            float viewportHeight = viewport.rect.height;
            float contentOverflow = contentHeight - viewportHeight;

            // Tính vị trí chuẩn hóa theo chiều dọc
            float normalizedPosition = (itemPositionY - viewportHeight/2 + contentHeight/2) / contentOverflow;

            // Đảm bảo giá trị nằm trong khoảng từ 0 đến 1
            normalizedPosition = Mathf.Clamp01(normalizedPosition);

            return normalizedPosition;
        }

        public static void SyncPosition(this RectTransform rectTransform, RectTransform target)
        {
            var thisCanvas = rectTransform.GetRootCanvas();
            var targetCanvas = target.GetRootCanvas();
            Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(targetCanvas.worldCamera, target.position);
        
            // Chuyển vị trí từ Screen Space sang Local Space trên canvas B
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform.parent as RectTransform, screenPosition, targetCanvas.worldCamera, out Vector2 localPoint);

            // Gán vị trí và scale cho 'b'
            rectTransform.localPosition = localPoint;
        }
        
        public static RectTransform RectTransform(this MonoBehaviour monoBehaviour)
        {
            if (monoBehaviour.transform is RectTransform rectTransform) return rectTransform;
            return monoBehaviour.GetComponent<RectTransform>();
        }
    }
}