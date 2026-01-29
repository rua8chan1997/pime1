using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HoldOnController : MonoBehaviour
{
    [SerializeField] private RectTransform         rect, containerRect;
    [SerializeField] private HorizontalLayoutGroup holdOnHorizontal;
    [SerializeField] private List<HoldOnItemBase>  holdOnItemBaseBases;
    private                  List<HoldOnItemBase>  holdOnItems;
    private                  int                   itemShowingIndex;
    private                  Sequence              showSeq;
    private                  float                 itemWidth;
    
    public void Init(string loseReason)
    {
        holdOnItems      = new List<HoldOnItemBase>();
        itemShowingIndex = 0;
        for (int i = 0; i < holdOnItemBaseBases.Count; i++)
        {
            holdOnItemBaseBases[i].LoseReason = loseReason;
            holdOnItemBaseBases[i].gameObject.SetActive(holdOnItemBaseBases[i].CanHold());
            if (holdOnItemBaseBases[i].CanHold()) holdOnItems.Add(holdOnItemBaseBases[i]);
        }

        if (holdOnItems.Count > 0)
        {
            CurrentHoldOnItemBase = holdOnItems[0];
        }
    }

    private void OnDisable()
    {
         showSeq?.Kill();
    }

    public void OnShowNextItem(float duration, Action onComplete)
    {
        showSeq?.Kill();
        showSeq = DOTween.Sequence();

        int itemIndex = itemShowingIndex;
        itemShowingIndex++;

        if (itemIndex >= holdOnItems.Count)
        {
            onComplete?.Invoke();
            return;
        }

        CurrentHoldOnItemBase = holdOnItems[itemIndex];

        if (itemWidth == 0)
            itemWidth = rect.rect.width;
        float itemAnchorX = -itemIndex * (itemWidth + holdOnHorizontal.spacing);
        showSeq
            .Insert(0f, containerRect.DOAnchorPosX(itemAnchorX, duration).SetEase(Ease.OutBack));
    }

    public HoldOnItemBase CurrentHoldOnItemBase { get; set; }

    public RectTransform ContainerRect => containerRect;
}