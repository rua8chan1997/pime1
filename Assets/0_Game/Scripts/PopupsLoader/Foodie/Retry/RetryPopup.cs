using _1_An_Assets.Script.Utilities.Popup;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RetryPopup : PopupView<RetryPopupModel>
{
    [SerializeField] private Button          retryButton;
    [SerializeField] private Button          closeButton;
    [SerializeField] private TextMeshProUGUI levelTmp;

    public event Action OnRetryClickAction;
    public event Action OnCloseClickAction;

    protected override void Awake()
    {
        base.Awake();
        retryButton.onClick.RemoveAllListeners();
        retryButton.onClick.AddListener(() => OnRetryClickAction?.Invoke());

        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(() => OnCloseClickAction?.Invoke());
    }

    public override void OnShow(RetryPopupModel model)
    {
        // PauseController.SetPauseCondition(PauseConditionType.RetryPopup, true);
        base.OnShow();
        levelTmp.text = $"Level {model.CurrentLevel}";
    }
    public override void OnClose()
    {
        base.OnClose();
        // PauseController.SetPauseCondition(PauseConditionType.RetryPopup, false);
    }

    public void PlayRetryAnimation(Action onComplete) { onComplete?.Invoke(); }
}