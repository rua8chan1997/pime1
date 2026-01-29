namespace Game.Popup.Setting
{
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    public class ToggleSettingButton : MonoBehaviour
    {
        [SerializeField] private GameObject _onImage;
        [SerializeField] private GameObject _offImage;
        [SerializeField] private Button     _button;

        private bool         _current;
        private Action<bool> _callback;

        public void SetUp(bool current, Action<bool> onToggleChanged)
        {
            _current          = current;
            _onImage.SetActive(current);
            _offImage.SetActive(!current);
            _callback         = onToggleChanged;
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(OnToggleChanged);
        }

        private void OnToggleChanged()
        {
            _current = !_current;
            _callback?.Invoke(_current);
        }
    }
}