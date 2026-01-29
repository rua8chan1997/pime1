using _1_An_Assets.Script.Utilities.Popup;
using System;
using DG.Tweening;
using Game.Popup;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoseGamePopup : PopupView<LoseGamePopupModel>
{
    [SerializeField] private HoldOnController holdOnController;
    [SerializeField] private TextMeshProUGUI  txtPrice1, txtPrice2;
    [SerializeField] private Button           monoPlayOnButton;
    [SerializeField] private Button           playOnButton;
    [SerializeField] private Button           adsButton;
    [SerializeField] private Button           closeButton;
    [SerializeField] private TMP_Text         _titleText;
    [SerializeField] private GameObject       _groupAdsRevive;
    [SerializeField] private CanvasGroup      _allCanvas;
    [SerializeField] private PressAction      _pressAction;
    [SerializeField] private EndGameShop      _endGameShop;

    public event Action OnPlayOnCoinClickAction;
    public event Action OnPlayOnAdsClickAction;
    public event Action OnFailClickAction;

    protected override void Awake()
    {
        base.Awake();
        if (monoPlayOnButton != null)
        {
            monoPlayOnButton.onClick.RemoveAllListeners();
            monoPlayOnButton.onClick.AddListener(() => OnPlayOnCoinClickAction?.Invoke());
        }

        if (playOnButton != null)
        {
            playOnButton.onClick.RemoveAllListeners();
            playOnButton.onClick.AddListener(() => OnPlayOnCoinClickAction?.Invoke());
        }

        if (adsButton != null)
        {
            adsButton.onClick.RemoveAllListeners();
            adsButton.onClick.AddListener(() => OnPlayOnAdsClickAction?.Invoke());
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() => OnFailClickAction?.Invoke());
        }

        if (_pressAction != null)
        {
            _pressAction.onPointerDown += OnPressDown;
            _pressAction.onPointerUp   += OnPressUp;
        }
    }

    public override void OnShow(LoseGamePopupModel model)
    {
        Debug.Log("OnShow called");
        _endGameShop.SetUp();
        base.OnShow(model);

        _titleText.text = model.title;

        adsButton.gameObject.SetActive(model.showAdsButton);
        monoPlayOnButton.gameObject.SetActive(!model.showAdsButton);
        _groupAdsRevive.gameObject.SetActive(model.showAdsButton);

        txtPrice1.text = $"<sprite=0> {model.revivePrice}";
        txtPrice2.text = $"<sprite=0> {model.revivePrice}";

        if (holdOnController != null)
        {
            holdOnController.Init(loseReason: Model.loseReason);
            holdOnController.OnShowNextItem(0f, null);
        }
    }

    public void PlayFailAnimation(Action onComplete)
    {
        if (holdOnController != null)
        {
            holdOnController.OnShowNextItem(0.35f, onComplete);
        }
        else
        {
            onComplete?.Invoke();
        }
    }

    private void OnPressDown()
    {
        _allCanvas?.DOKill();
        _allCanvas?.DOFade(0, 0.5f);
    }

    private void OnPressUp()
    {
        _allCanvas?.DOKill();
        _allCanvas?.DOFade(1, 0.5f);
    }
}