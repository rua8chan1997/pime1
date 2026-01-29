using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NavigatorField : MonoBehaviour
{
    [Header("FIELDS")]
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private Button button;
    [SerializeField] private Transform iconTrans;
    [SerializeField] private Image iconImage;
    [SerializeField] private Image selectingImage;
    [SerializeField] private TextMeshProUGUI titleTmp;
    // [SerializeField] private GameObject selectBG;
    
    [Header("ICON ANIMATION")]
    [SerializeField] private float iconSelectScale = 1.2f;
    [SerializeField] private float iconDeselectScale = 1f;
    [SerializeField] private Color iconSelectColor = Color.white;
    [SerializeField] private Color iconDeselectColor = Color.white;

    public RectTransform RectTransform => rectTransform;
    public RectTransform SelectingRectTransform => selectingImage.rectTransform;
    
    public Action OnSelectedCallback { get; set; }
    public Action OnDeselectedCallback { get; set; }
    public Action OnClick { get; set; }
    public int PageIndex { get; set; }

    public float DefaultSizeX { get; set; }

    public float YSelect = 128;

    private void Awake()
    {
        titleTmp.color = new Color(1f, 1f, 1f, 0f);
    }

    public void AddButtonListener()
    {
        button.onClick.AddListener(() =>
        {
            Debug.Log("Click");

            //AudioManager.Instance.Play(AudioManager.SoundName.Click);
            //AudioManager.OnclickShake();
            OnClick?.Invoke();
        });
    }

    public void Setup(int pageIndex, Action onClickAction)
    {
        OnClick = onClickAction;
        PageIndex = pageIndex;
    }

    private Sequence _selectSeq;
    
    public void OnSelect()
    {
        // selectBG.SetActive(true);
        
        OnSelectedCallback?.Invoke();
        _selectSeq?.Kill();
        _selectSeq = DOTween.Sequence();
        var yDeltaSize = rectTransform.sizeDelta.y;
        _selectSeq
            .Insert(0f, iconTrans.transform.DOScale(iconSelectScale, 0.15f))
            .Insert(0, iconTrans.transform.DOLocalMoveY(YSelect, 0.2f))
            .Insert(0.1f, titleTmp.DOFade(1f, 0.15f))
            .Insert(0, rectTransform.DOSizeDelta(new Vector2(DefaultSizeX * 1.5f, yDeltaSize), 0.2f).SetEase(Ease.OutSine))
            .Insert(0, selectingImage.DOFade(1f, 0.15f));
        
        if (iconImage != null)
        {
            _selectSeq.Insert(0f, iconImage.DOColor(iconSelectColor, 0.15f));
        }
    }

    public void OnDeSelect()
    {
        // selectBG.SetActive(false);
        OnDeselectedCallback?.Invoke();
        _selectSeq?.Kill();
        _selectSeq = DOTween.Sequence();
        var yDeltaSize = rectTransform.sizeDelta.y;
        _selectSeq.Insert(0, iconTrans.transform.DOScale(iconDeselectScale, 0.2f))
            .Insert(0, iconTrans.transform.DOLocalMoveY(110, 0.2f))
            .Insert(0f, titleTmp.DOFade(0f, 0.15f))
            .Insert(0, rectTransform.DOSizeDelta(new Vector2(DefaultSizeX, yDeltaSize), 0.2f).SetEase(Ease.OutSine))
            .Insert(0, selectingImage.DOFade(0f, 0.15f));
        
        if (iconImage != null)
        {
            _selectSeq.Insert(0, iconImage.DOColor(iconDeselectColor, 0.2f));
        }
    }

    private void OnDestroy()
    {
        _selectSeq?.Kill();
    }

    public void SetDefaultSize()
    {
        rectTransform.sizeDelta = new Vector2(DefaultSizeX, rectTransform.sizeDelta.y);
    }
}
