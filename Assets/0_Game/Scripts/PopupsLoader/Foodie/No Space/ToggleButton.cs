namespace Game.Popup
{
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    public class ToggleButton : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image  _image;
        [SerializeField] private Sprite _onSprite;
        [SerializeField] private Sprite _offSprite;

        public event Action onClick;

        private void Awake()
        {
            _button.onClick.AddListener(()  => onClick?.Invoke());
        }
        
        public void SetState(bool on)
        {
            _image.sprite = on ? _onSprite : _offSprite;
            _button.interactable = !on;
        }
    }
}