using _1_An_Assets.Script.Utilities.Popup;
using System;
using Falcon.Modules.Lives.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RefillHeartPopup : PopupView<RefillHeartPopupModel>
{
    [SerializeField] private Button            closeButton;
    [SerializeField] private Button            watchButton;
    [SerializeField] private Button            coinButton;
    [SerializeField] private TextMeshProUGUI   heartQuantityTmp;
    [SerializeField] private TextMeshProUGUI   coinPriceTmp;
    [SerializeField] private CountdownTmpBasic countdownController;
    [SerializeField] private GameObject        countdownFrame;
    [SerializeField] private TextMeshProUGUI   titleText;
    
    private const string STAMINA_ID = "Lives";

    public event Action OnWatchClickAction;
    public event Action OnCoinClickAction;
    public event Action OnCloseClickAction;

    protected override void Awake()
    {
        base.Awake();
        
        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(() => OnCloseClickAction?.Invoke());
        
        watchButton.onClick.RemoveAllListeners();
        watchButton.onClick.AddListener(() => OnWatchClickAction?.Invoke());
        
        coinButton.onClick.RemoveAllListeners();
        coinButton.onClick.AddListener(() => OnCoinClickAction?.Invoke());
    }

    public override void OnShow(RefillHeartPopupModel model)
    {
        base.OnShow(model);
        titleText.text = Model.PopupTitle;
        UpdateUI();
        
        RegisterStaminaUpdate();
    }

    public override void OnClose()
    {
        UnregisterStaminaUpdate();
        base.OnClose();
    }

    private void RegisterStaminaUpdate()
    {
        StaminaManager.onUpdateStaminaAction += OnStaminaUpdated;
        OnStaminaUpdated(STAMINA_ID, StaminaManager.GetStaminaData(STAMINA_ID));
        
        if (countdownController != null)
        {
            countdownController.onAutoCompleteAction = () =>
            {
                OnStaminaUpdated(STAMINA_ID, StaminaManager.GetStaminaData(STAMINA_ID));
            };
        }
    }

    private void UnregisterStaminaUpdate()
    {
        StaminaManager.onUpdateStaminaAction -= OnStaminaUpdated;
        
        if (countdownController != null)
        {
            countdownController.ResetAndStop();
            countdownController.onAutoCompleteAction = null;
        }
    }

    private void OnStaminaUpdated(string staminaId, StaminaData data)
    {
        Debug.Log("Stamina updated: " + staminaId);
        if (staminaId != STAMINA_ID) return;

        int currentHeart = StaminaManager.GetStaminaQuantity(STAMINA_ID);
        bool isMax = StaminaManager.IsMaxStamina(STAMINA_ID);
        bool isUnlimited = StaminaManager.IsUnlimitedStamina(STAMINA_ID);

        if (heartQuantityTmp != null)
        {
            heartQuantityTmp.text = currentHeart.ToString();
        }

        if (countdownFrame != null)
        {
            countdownFrame.SetActive(!isMax && !isUnlimited);
        }

        if (countdownController != null)
        {
            if (!isMax && !isUnlimited)
            {
                double secondsLeft = StaminaManager.SecondsLeftUntilNextRegen(STAMINA_ID);
                countdownController.InitTimeAndAutoCountdown(secondsLeft);
            }
            else if (isUnlimited)
            {
                double secondsLeft = StaminaManager.UnlimitedStaminaSecondsLeft(STAMINA_ID);
                countdownController.InitTimeAndAutoCountdown(secondsLeft);
            }
            else
            {
                countdownController.ResetAndStop();
            }
        }
    }

    private void UpdateUI()
    {
        if (Model == null) return;

        if (coinPriceTmp != null)
        {
            coinPriceTmp.text = $"<sprite=0> {Model.CoinPrice}";
        }

        heartQuantityTmp.text = StaminaManager.GetStaminaQuantity().ToString();
        double secondsLeft = StaminaManager.SecondsLeftUntilNextRegen();
        countdownController.InitTimeAndAutoCountdown(secondsLeft);
    }

    private void OnDestroy()
    {
        UnregisterStaminaUpdate();
    }
}

