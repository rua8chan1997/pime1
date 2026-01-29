namespace Game.Gameplay.Booster
{
    using System;
    using DG.Tweening;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;
    using Falcon.Helpers.EventBus;
    using Events;
    using Base;
    using Falcon.Modules.UI.Toast.Runtime;
    using Manager;
    using Game.Manager;
    using Game.Manager.GameplayUI;

    public class BoosterButtonController : MonoBehaviour, IBlockable
    {
        [Header("View References")] 
        [SerializeField] private Image iconImage, baseImage;
        [SerializeField] private Sprite          normalSpr, lockSpr;
        [SerializeField] private CanvasGroup     mainCanvasGroup;
        [SerializeField] private TextMeshProUGUI quantityText;
        [SerializeField] private GameObject      numberGroup;
        [SerializeField] private GameObject      plusIcon;
        [SerializeField] private GameObject      lockOverlay;
        [SerializeField] private TextMeshProUGUI levelUnlockText;
        [SerializeField] private Button          button;
        [SerializeField] private Color           lockColor;

        [Tooltip("Set this in the Inspector. It must match the BoosterIndex in a BoosterData asset.")] [SerializeField]
        private int boosterIndex;

        public int BoosterIndex => boosterIndex;

        public event Action<int> OnBoosterUsed;
        public event Action<int> OnNeedMoreBooster;

        private int _currentQuantity;
        private bool _isLocked;
        private Sequence _seq;
        private bool _afterFailed;
        private InGameUICanvas _inGameUICanvas;

        private void OnEnable()
        {
            if (button != null)
            {
                button.onClick.AddListener(OnButtonClicked);
            }

            GameEvent<LoseGameSignal>.Register(GameEventConst.LOSE_GAME, OnLoseGame, this);
        }

        private void OnDisable()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(OnButtonClicked);
            }

            GameEvent<LoseGameSignal>.Unregister(GameEventConst.LOSE_GAME, OnLoseGame, this);
        }

        public void Initialize(int initialQuantity, bool isLocked)
        {
            _currentQuantity = initialQuantity;
            _isLocked = isLocked;
            _afterFailed = false;

            UpdateView();
        }

        public void OnBoosterQuantityChanged(int index, int newQuantity)
        {
            if (boosterIndex != index) return;
            bool isAddBooster = newQuantity > _currentQuantity;
            _currentQuantity = newQuantity;
            UpdateView();
            if (isAddBooster)
            {
                _seq?.Kill();
                _seq = DOTween.Sequence();
                _seq.Insert(0, this.transform.DOScale(1.2f, 0.15f).SetLoops(2, LoopType.Yoyo));
            }
        }

        private void UpdateView()
        {
            if (_isLocked)
            {
                if (iconImage != null)
                    iconImage.sprite = lockSpr;

                if (baseImage != null)
                {
                    baseImage.color = lockColor;
                }
                
                if (mainCanvasGroup != null)
                    mainCanvasGroup.alpha = 0.6f;
                
                if (numberGroup != null)
                {
                    numberGroup.SetActive(false);
                }

                if (plusIcon != null)
                {
                    plusIcon.SetActive(false);
                }
            }
            else
            {
                if (lockOverlay != null)
                {
                    lockOverlay.SetActive(_isLocked);
                }
                
                if (iconImage != null)
                    iconImage.sprite = normalSpr;
                
                if (baseImage != null)
                    baseImage.color = Color.white;

                if (mainCanvasGroup != null)
                    mainCanvasGroup.alpha = 1f;
                
                bool hasBooster = _currentQuantity > 0;
                if (numberGroup != null)
                {
                    numberGroup.SetActive(hasBooster);
                }

                if (plusIcon != null)
                {
                    plusIcon.SetActive(!hasBooster && !_isLocked);
                }

                if (quantityText != null)
                {
                    quantityText.text = _currentQuantity.ToString();
                }
            }
        }

        private void OnButtonClicked()
        {
            if (_isLocked)
            {
                return;
            }
            if (!InteractionBlocker.Instance.CanInteract(this)) return;
            if (InGameManager.Instance.LevelState != 0) return;

            if (_currentQuantity > 0)
            {
                if (!InGameManager.Instance.BoosterManager.CanUseBooster(boosterIndex))
                {
                    GameEvent<string>.Emit(Const.EVENT_OPEN_UI, "Can't use booster now. Try later!");
                    return;
                }
                
                OnBoosterUsed?.Invoke(BoosterIndex);

                if (_inGameUICanvas != null)
                {
                    Debug.Log("Have UI");
                    _inGameUICanvas.ShowInGameBoosterAnimation(boosterIndex, () =>
                    {
                        var signal = new UseBoosterSignal
                        {
                            boosterIndex = this.boosterIndex,
                            isFromRewardVideo = false,
                            isAfterFailed = _afterFailed
                        };
                        GameEvent<UseBoosterSignal>.Emit(GameEventConst.USE_BOOSTER, signal);
                    });
                }
                else
                {
                    Debug.Log("No UI");
                    
                    var signal = new UseBoosterSignal
                    {
                        boosterIndex = this.boosterIndex,
                        isFromRewardVideo = false,
                        isAfterFailed = _afterFailed
                    };
                    GameEvent<UseBoosterSignal>.Emit(GameEventConst.USE_BOOSTER, signal);
                }
            }
            else
            {
                OnNeedMoreBooster?.Invoke(BoosterIndex);
            }
        }

        public void OnBoosterResourceAmountChange(long amount, string id)
        {
            OnBoosterQuantityChanged(BoosterIndex, (int)amount);
        }

        private void OnLoseGame(LoseGameSignal signal) { _afterFailed = true; }
        public bool IsBlocked { get; set; }
    }
}