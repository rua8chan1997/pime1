using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Game.Utilities;
using UnityEngine;
using UnityEngine.UI;

public class Navigator : MonoBehaviour
{
    [SerializeField] private float                showBannerOffset = -100f;
    [SerializeField] private List<RectTransform>  rects;
    [SerializeField] private RectTransform        selectingRect;
    public                   List<NavigatorField> navigatorFields;

    private bool             _initialized = false;
    public event Action<int> OnTabSelected;

    private void Awake() { InitFields(); }

    private void OnEnable()
    {
        if (!_initialized)
        {
            _initialized = true;
            StartCoroutine(InitNextFrame());
        }
    }

    private IEnumerator InitNextFrame()
    {
        yield return new WaitForSeconds(0.25f); // đợi 1 frame cho Canvas + layout settle
        CurrentPanel.OnSelect();
        UpdateSelectingVisuals(CurrentPanel.PageIndex);
    }


    public void UpdateTabVisuals(int index)
    {
        if (CurrentPanel != null && CurrentPanel.PageIndex == index) return;

        if (CurrentPanel != null)
        {
            CurrentPanel.OnDeSelect();
        }

        CurrentPanel = navigatorFields[index];
        CurrentPanel.OnSelect();

        UpdateSelectingVisuals(index);
    }

    public void UpdateSelectingVisuals(int index)
    {
        selectingRect.sizeDelta = navigatorFields[index].SelectingRectTransform.rect.size;
        selectingRect
            .DOAnchorPos(
                selectingRect.parent.InverseTransformPoint(navigatorFields[index].SelectingRectTransform.position),
                0.15f).SetEase(Ease.OutSine);
    }

    void InitFields()
    {
        for (int i = 0; i < navigatorFields.Count; i++)
        {
            int    tempI        = i;
            Canvas root         = (transform as RectTransform).GetRootCanvas();
            var    canvasScaler = root.GetComponent<CanvasScaler>();
            float  canvasWidth  = canvasScaler.referenceResolution.x;

            var itemp = i;

            navigatorFields[itemp].DefaultSizeX = canvasWidth / (navigatorFields.Count + 0.5f);
            navigatorFields[itemp].SetDefaultSize();
            navigatorFields[itemp].Setup(itemp, () => OnTabSelected?.Invoke(tempI));
            navigatorFields[itemp].AddButtonListener();
            navigatorFields[itemp].OnDeSelect();
            selectingRect.sizeDelta = navigatorFields[itemp].RectTransform.rect.size;
        }
    }

    public void OnBannerAdsShow(bool isBannerShow)
    {
        foreach (var t in rects)
            t.anchoredPosition = !isBannerShow ? Vector2.zero : new Vector2(0, showBannerOffset);
    }

    private NavigatorField CurrentPanel { get; set; }
}