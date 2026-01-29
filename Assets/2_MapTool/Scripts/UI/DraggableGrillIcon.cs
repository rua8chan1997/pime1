using System;
using Game.Scripts.Level;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MapTool.UI
{
    public class DraggableGrillIcon : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public static event Action<DraggableGrillIcon, PointerEventData> OnIconDropped;
        
        public MechanicType GrillType { get; private set; }
        
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Image iconImage;

        private Transform _canvasTransform;
        private GameObject _draggingIcon;
        private RectTransform _draggingIconRect;

        public void Initialize(MechanicType type, Transform canvasTransform)
        {
            GrillType = type;
            _canvasTransform = canvasTransform;
            
            if(nameText != null)
            {
                nameText.text = type.ToString();
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _draggingIcon = new GameObject("Dragging Icon");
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
                _canvasTransform as RectTransform, 
                eventData.position, 
                eventData.pressEventCamera, 
                out Vector2 localPoint);
            _draggingIconRect.localPosition = localPoint;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            OnIconDropped?.Invoke(this, eventData);
            Destroy(_draggingIcon);
        }
    }
}
