using System;
using System.Collections.Generic;
using UnityEngine;
using Button = UnityEngine.UI.Button;

public class HomePage : PageBase
{
    [Header("UI References")]
    [SerializeField] private AvatarUI avatarUI;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _removeAdsBundleButton;
    [SerializeField] private LevelButtonUIController levelButtonUIController;
    [SerializeField] private CollectorResourcesManagerProvider collectorResourcesManager;
    public event Action OnPlayButtonClicked;
    public event Action OnSettingButtonClicked;
    public event Action OnRemoveAdsBundleButtonClicked;

    protected override void Awake()
    {
        base.Awake();

        levelButtonUIController.Button.onClick.AddListener(InvokePlayButtonEvent);
        _settingsButton.onClick.AddListener(InvokeSettingButtonEvent);
        if (_removeAdsBundleButton != null)
        {
            _removeAdsBundleButton.onClick.AddListener(InvokeRemoveAdsBundleButtonEvent);
        }
    }

    protected void OnEnable()
    {
        if (collectorResourcesManager != null)
        {
            collectorResourcesManager.StartPlaySequentialCollectItems(new Dictionary<int, int>()
            {
                { (int)CollectorResourcesManagerProvider.CollectItemType.Coin, collectorResourcesManager.GetCacheValue((int)CollectorResourcesManagerProvider.CollectItemType.Coin)},
                { (int)CollectorResourcesManagerProvider.CollectItemType.Star, collectorResourcesManager.GetCacheValue((int)CollectorResourcesManagerProvider.CollectItemType.Star)},
            }, null);
        }

    }

    protected void OnDisable()
    {

    }

    private void OnDestroy()
    {
        _settingsButton.onClick.RemoveListener(InvokeSettingButtonEvent);
        if (_removeAdsBundleButton != null)
        {
            _removeAdsBundleButton.onClick.RemoveListener(InvokeRemoveAdsBundleButtonEvent);
        }
    }

    private void InvokePlayButtonEvent()
    {
        OnPlayButtonClicked?.Invoke();
    }

    private void InvokeSettingButtonEvent()
    {
        OnSettingButtonClicked?.Invoke();
    }

    private void InvokeRemoveAdsBundleButtonEvent()
    {
        OnRemoveAdsBundleButtonClicked?.Invoke();
    }

    public void SetLevelText(int levelIndex)
    {
        levelButtonUIController.RefreshUI(levelIndex);
    }

    public Button GetRemoveAdsBundleButton()
    {
        return _removeAdsBundleButton;
    }
}