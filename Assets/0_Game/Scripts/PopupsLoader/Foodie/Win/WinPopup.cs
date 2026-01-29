using _1_An_Assets.Script.Utilities.Popup;
using DG.Tweening;
using Spine.Unity;
using System;
using System.Text.RegularExpressions;
using Game.Gameplay.Utilities;
using Game.Popup.Win;
using Game.Scripts.Level;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinPopup : PopupView<WinPopupModel>
{
    [SerializeField] private Button          continueButton, adsBtn;
    [SerializeField] private TextMeshProUGUI txtReward,      txtAdsReward;
    [SerializeField] private SliderUI        slide;
    //[SerializeField] private SkeletonGraphic victoryTitleSkeletonGraphic;
    [SerializeField] private GameObject      adsContainer;
    [SerializeField] private Transform       arrowTrans;
    [SerializeField] private GameObject[]    xValueObjs;
    [SerializeField] private GameObject      currentObject;
    //[SerializeField] private GameObject      lockAction;
    [SerializeField] private NewFeatureBar   newFeatureBar;


    [Header("New feature popup")] [SerializeField]
    private Button acceptNewFeatureButton;

    [SerializeField] private Image           featureIcon;
    [SerializeField] private SkeletonGraphic newFeatureSkeletonGraphic;
    [SerializeField] private TextMeshProUGUI featureDescription;
    [SerializeField] private GameObject      featuresContainer;
    [SerializeField] private CanvasGroup     featureCanvasGroup;

    private Tween              _arrowTween;
    private int                _coin;
    private float      _xValue = 1.5f;
    public event Action        OnContinueClickAction;
    public event Action<float> OnAdsBonusRewardClickAction;
    private float              _rotateAngle = 15f;
    private int                _prevFeatureLevel;
    private int                _nextFeatureLevel;
    private int                _currentLevel;
    private MechanicType       _nextMechanic;


    protected override void Awake()
    {
        base.Awake();
        continueButton.onClick.AddListener(OnContinueClick);
        adsBtn.onClick.AddListener(OnAdsButtonClick);
        if (acceptNewFeatureButton != null)
        {
            acceptNewFeatureButton.onClick.AddListener(OnAcceptNewFeatureClick);
        }
    }

    protected override float BackgroundAlpha() { return 255f; }

    void OnContinueClick() { OnContinueClickAction?.Invoke(); }

    private void OnAdsButtonClick() { OnAdsBonusRewardClickAction?.Invoke(_xValue); }

    public override void OnShow(WinPopupModel model)
    {
        Init(model.levelData.levelIndex, model.coin);

        //PlayVictoryAnim();

        base.OnShow();
    }

    public void StopArrow()
    {
        _arrowTween?.Kill();
        GetXValue();
    }

    public void UpdateUIAfterShowAds()
    {
        continueButton.gameObject.SetActive(true);
        adsBtn.gameObject.SetActive(false);
    }

    private void Init(int level, int coin)
    {
        _currentLevel     = level;
        adsBtn.gameObject.SetActive(true);
        _coin = coin;

        _arrowTween?.Kill();

        txtReward.text              = $"<sprite=0> {_coin}";
        _xValue                     = 1.5f;
        txtAdsReward.text           = "<sprite=0> " + Mathf.RoundToInt(_coin * _xValue);
        arrowTrans.localEulerAngles = new Vector3(0, 0, -_rotateAngle);
        if (currentObject != null)
        {
            currentObject.SetActive(false);
            currentObject = xValueObjs[0];
            currentObject.SetActive(true);
        }

        _arrowTween = arrowTrans.DORotate(new Vector3(0, 0, _rotateAngle), 1).SetEase(Ease.InOutQuad).SetUpdate(true).SetLoops(-1, LoopType.Yoyo).OnUpdate(GetXValue);
        newFeatureBar.Init();
        if (_nextMechanic != 0)
        {
            newFeatureBar.Setup(_currentLevel, _prevFeatureLevel, _nextFeatureLevel, AssetLoadingManager.GetFeatureIconSprite(_nextMechanic.ToString()));
        }
    }

    public void CheckAndShowFeaturePopup()
    {
        if (_nextFeatureLevel > 0 && _nextFeatureLevel > _prevFeatureLevel)
        {
            newFeatureBar.UpdateProgressAnim(() =>
            {
                ShowNewFeaturePopup(_nextMechanic);
            });
        }
    }
    
    private Sequence _showNewFeatureSequence;
    private void ShowNewFeaturePopup(MechanicType type)
    {
        string featureName = type.ToString();
        string result      = Regex.Replace(featureName, "((?<!^)[A-Z][a-z]|(?<!^)(?<![A-Z])[A-Z])", " $1");
        featureDescription.text                = $"You have unlocked\n<color=#FFE00A>{result}</color>";
        featureIcon.sprite                     = AssetLoadingManager.GetFeatureIconSprite(featureName);
        featuresContainer.transform.localScale = Vector3.zero;
        newFeatureSkeletonGraphic.gameObject.SetActive(false);
        featureCanvasGroup.alpha = 0;
        featureCanvasGroup.gameObject.SetActive(true);

        _showNewFeatureSequence?.Kill();
        _showNewFeatureSequence = DOTween.Sequence();

        _showNewFeatureSequence.Append(featuresContainer.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack));
        _showNewFeatureSequence.Append(featureCanvasGroup.DOFade(1, 0.3f));

        _showNewFeatureSequence.OnComplete(() =>
        {
            newFeatureSkeletonGraphic.gameObject.SetActive(true);
            Spine.TrackEntry trackEntry = newFeatureSkeletonGraphic.AnimationState.SetAnimation(0, "appear", false);

            if (this.gameObject.activeInHierarchy)
            {
                DOVirtual.DelayedCall(1, () =>
                {
                    // if (!AudioManager.IsNull)
                    //     AudioManager.Instance.Play(AudioManager.SoundName.Ting);
                });
            }

            trackEntry.Complete += (_) =>
            {
                //lockAction.SetActive(false);
                newFeatureSkeletonGraphic.AnimationState.SetAnimation(0, "idle", true);
            };
        });
    }

    private void OnAcceptNewFeatureClick() { HideNewFeaturePopup(); }

    private void HideNewFeaturePopup()
    {
        _showNewFeatureSequence?.Kill();
        _showNewFeatureSequence = DOTween.Sequence();

        _showNewFeatureSequence.Append(featureCanvasGroup.DOFade(0, 0.2f));
        _showNewFeatureSequence.Append(featuresContainer.transform.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack));

        _showNewFeatureSequence.OnComplete(() =>
        {
            newFeatureSkeletonGraphic.gameObject.SetActive(false);
            featureCanvasGroup.gameObject.SetActive(false);
        });
    }

    private void GetXValue()
    {
        float zRotate               = arrowTrans.localEulerAngles.z;
        if (zRotate > 180f) zRotate -= 360f;
        if (zRotate > 13f)
        {
            if (Mathf.Abs(_xValue - 2f) > 0.0001f)
            {
                _xValue = 1.5f;
                if (currentObject != null) currentObject.SetActive(false);
                currentObject = xValueObjs[0];
                currentObject.SetActive(true);
                txtAdsReward.text     = "<sprite=0> " + Mathf.RoundToInt(_coin * _xValue);
            }
        }
        else if (zRotate > 4.5f)
        {
            if (Mathf.Abs(_xValue - 3f) > 0.0001f)
            {
                _xValue = 2f;
                if (currentObject != null) currentObject.SetActive(false);
                currentObject = xValueObjs[1];
                currentObject.SetActive(true);
                txtAdsReward.text     = "<sprite=0> " + Mathf.RoundToInt(_coin * _xValue);
            }
        }
        else if (zRotate > -4.5f)
        {
            if (Mathf.Abs(_xValue - 5f) > 0.0001f)
            {
                _xValue = 3f;
                if (currentObject != null) currentObject.SetActive(false);
                currentObject = xValueObjs[2];
                currentObject.SetActive(true);
                txtAdsReward.text     = "<sprite=0> " + Mathf.RoundToInt(_coin * _xValue);
            }
        }
        else if (zRotate > -13f)
        {
            if (Mathf.Abs(_xValue - 3f) > 0.0001f)
            {
                _xValue = 2f;
                if (currentObject != null) currentObject.SetActive(false);
                currentObject = xValueObjs[3];
                currentObject.SetActive(true);
                txtAdsReward.text     = "<sprite=0> " + Mathf.RoundToInt(_coin * _xValue);
            }
        }
        else
        {
            if (Mathf.Abs(_xValue - 2f) > 0.0001f)
            {
                _xValue = 1.5f;
                if (currentObject != null) currentObject.SetActive(false);
                currentObject = xValueObjs[4];
                currentObject.SetActive(true);
                txtAdsReward.text     = "<sprite=0> " + Mathf.RoundToInt(_coin * _xValue);
            }
        }
    }
}