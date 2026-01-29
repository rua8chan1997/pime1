using System;
using MapTool.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MapTool.UI
{
    public class DraggableItemIcon : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public ItemDefinition ItemData { get; private set; }
        
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Image iconImage;

        private CanvasGroup _canvasGroup;

        private Transform _canvasTransform;
        private GameObject _draggingIcon;
        private RectTransform _draggingIconRect;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            if (_canvasGroup == null)
            {
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }
        
        public void Initialize(ItemDefinition itemData, Transform canvasTransform)
        {
            ItemData = itemData;
            _canvasTransform = canvasTransform;
            
            if(nameText != null) nameText.text = itemData.id.ToString();
            if(iconImage != null) iconImage.sprite = itemData.sprite;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _canvasGroup.blocksRaycasts = false;

            _draggingIcon = new GameObject("Dragging Item Icon");
            _draggingIcon.transform.SetParent(_canvasTransform, false);
            _draggingIcon.transform.SetAsLastSibling();
            _draggingIcon.AddComponent<CanvasRenderer>();
            var image = _draggingIcon.AddComponent<Image>();
            image.sprite = iconImage.sprite;
            image.raycastTarget = false;

            _draggingIconRect = _draggingIcon.GetComponent<RectTransform>();
            _draggingIconRect.sizeDelta = GetComponent<RectTransform>().sizeDelta;
        }

        public void OnDrag(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasTransform as RectTransform, eventData.position, 
                eventData.pressEventCamera, out Vector2 localPoint);
            _draggingIconRect.localPosition = localPoint;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _canvasGroup.blocksRaycasts = true;
            if(_draggingIcon != null) Destroy(_draggingIcon);
            Destroy(this.gameObject);
            Debug.Log("OnEndDrag: " + _draggingIconRect.sizeDelta);
        }

        private void OnDestroy()
        {
            if (_draggingIcon != null)
            {
                Destroy(_draggingIcon);
            }
        }
    }
}
