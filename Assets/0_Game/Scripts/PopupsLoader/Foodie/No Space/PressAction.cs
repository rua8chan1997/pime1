namespace Game.Popup
{
    using System;
    using UnityEngine;
    using UnityEngine.EventSystems;

    public class PressAction : MonoBehaviour , IPointerDownHandler, IPointerUpHandler
    {
        public event Action onPointerDown;
        public event Action onPointerUp;
        
        public void OnPointerDown(PointerEventData eventData)
        {
            onPointerDown?.Invoke();
        }
        public void OnPointerUp(PointerEventData eventData)
        {
            onPointerUp?.Invoke();
        }
    }
}