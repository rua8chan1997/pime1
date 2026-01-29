using _1_An_Assets.Script.Utilities.Popup;
using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Gameplay.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FailPopup : PopupView<FailPopupModel>
{
    [SerializeField] private Button          _closeButton;
    [SerializeField] private Button          _leveButton;
    [SerializeField] private TextMeshProUGUI levelTmp;
    [SerializeField] private Transform       _resourcesParent;
    [SerializeField] private GameObject      _resourcePrefab;
    
    private List<GameObject> _resourceList = new List<GameObject>();

    public event Action OnCloseClickAction;
    public event Action OnHomeClickAction;
    
    protected override void Awake()
    {
        base.Awake();
        _closeButton.onClick.RemoveAllListeners();
        _closeButton.onClick.AddListener(() => OnCloseClickAction?.Invoke());
        
        _leveButton.onClick.RemoveAllListeners();
        _leveButton.onClick.AddListener(() => OnHomeClickAction?.Invoke());
    }

    private Sequence _showSeq;
    public override void OnShow(FailPopupModel model)
    {
        base.OnShow(model);
        levelTmp.text = $"Level {model.CurrentLevel}";
        
        if (Model.ResourceValues != null)
        {
            foreach (var resourceValue in Model.ResourceValues)
            {
                var go = GameManagerLucNN.ins.Rent(_resourcePrefab, _resourcesParent);
                go.transform.localScale = Vector3.zero;
                var image = go.GetComponent<Image>();
                image.sprite = AssetLoadingManager.GetIconSprite(resourceValue.Key);
                var valueText = go.GetComponentInChildren<TextMeshProUGUI>();
                valueText.text = $"-{resourceValue.Value}";
                _resourceList.Add(go);
            }

            onShowCompleteAction += () =>
            {
                _showSeq?.Kill();
                _showSeq = DOTween.Sequence();
                for (int i = 0; i < _resourceList.Count; i++)
                {
                    _showSeq.Insert(i * 0.01f, _resourceList[i].transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack));
                }
            };
        }
    }

    private void OnDisable()
    {
        _showSeq?.Kill();
    }

    public override void OnClose()
    {
        base.OnClose();
        foreach (var resource in _resourceList)
        {
            resource.transform.SetParent(null);
            GameManagerLucNN.ins.Return(resource);
        }
        
        _resourceList.Clear();
    }
}