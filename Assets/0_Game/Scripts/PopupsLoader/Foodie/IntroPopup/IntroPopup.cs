namespace Game.Popup.Intro
{
    using System;
    using System.Collections.Generic;
    using _1_An_Assets.Script.Utilities.Popup;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class IntroPopup : PopupView<IntroPopupModel>
    {
        [SerializeField] private TextMeshProUGUI          _title;
        [SerializeField] private PreBoosterSelectionFrame _magicWand;
        [SerializeField] private PreBoosterSelectionFrame _hammer;
        [SerializeField] private LevelButtonUIController _levelButton;
        [SerializeField] private Button                   _playButton;
        [SerializeField] private Button                   _playWithBooster;
        [SerializeField] private Button                   _closeButton;

        private readonly HashSet<int> _selectedBoosterIndices = new HashSet<int>();

        public event Action           OnCloseButtonClicked;
        public event Action           OnPlayButtonClicked;
        public event Action           OnPlayWithBoosterClicked;
        public event Action<int, bool> OnBoosterSelectionChanged;

        public bool IsMagicWandSelected => _magicWand != null && _magicWand.IsSelected;
        public bool IsHammerSelected    => _hammer != null && _hammer.IsSelected;
        public IReadOnlyCollection<int> SelectedBoosterIndices => _selectedBoosterIndices;

        protected override void Awake()
        {
            base.Awake();
            if (_magicWand != null)
            {
                _magicWand.OnFrameClicked += OnBoosterFrameClicked;
            }

            if (_hammer != null)
            {
                _hammer.OnFrameClicked += OnBoosterFrameClicked;
            }
        }

        private void OnDestroy()
        {
            if (_magicWand != null)
            {
                _magicWand.OnFrameClicked -= OnBoosterFrameClicked;
            }

            if (_hammer != null)
            {
                _hammer.OnFrameClicked -= OnBoosterFrameClicked;
            }
        }

        public override void OnShow(IntroPopupModel model)
        {
            base.OnShow(model);

            _title.text = $"Level {Model.Level}";

            _selectedBoosterIndices.Clear();

            if(_levelButton != null)
            {
                _levelButton.RefreshUI(Model.Level);
            }

            _playButton.onClick.RemoveAllListeners();
            _playWithBooster.onClick.RemoveAllListeners();
            _closeButton.onClick.RemoveAllListeners();
            _playButton.onClick.AddListener(ClickPlayButton);
            _playWithBooster.onClick.AddListener(ClickPlayWithBooster);
            _closeButton.onClick.AddListener(ClickCloseButton);
        }

        private void OnBoosterFrameClicked(PreBoosterSelectionFrame frame)
        {
            if (frame == null) return;

            if (!frame.CanSelect) return;

            bool newState = !frame.IsSelected;
            frame.SetSelected(newState);

            if (newState)
            {
                _selectedBoosterIndices.Add(frame.BoosterIndex);
            }
            else
            {
                _selectedBoosterIndices.Remove(frame.BoosterIndex);
            }

            OnBoosterSelectionChanged?.Invoke(frame.BoosterIndex, newState);
        }

        private void ClickPlayButton() { OnPlayButtonClicked?.Invoke(); }

        private void ClickPlayWithBooster() { OnPlayWithBoosterClicked?.Invoke(); }

        private void ClickCloseButton() { OnCloseButtonClicked?.Invoke(); }
    }
}