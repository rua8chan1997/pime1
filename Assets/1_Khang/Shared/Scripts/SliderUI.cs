using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SliderUI : MonoBehaviour
{
    [SerializeField] private RectTransform slider, fill;
    [SerializeField] private TextMeshProUGUI txtProgress;
    private int currentAmout = 0;
    public void SetSlide(int amount, int max, bool dotween, Action onComplete = null)
    {
        Debug.LogError(slider.sizeDelta.y);
        if(dotween)
        {
            fill.DOSizeDelta(new Vector2((float)amount / max * slider.sizeDelta.x, slider.sizeDelta.y), 0.75f).SetEase(Ease.OutFlash).SetUpdate(true).OnComplete(() =>
            {
                onComplete?.Invoke();
            });

            if(txtProgress != null)
            {

                DOTween.To(() => currentAmout, x => currentAmout = x, amount, 0.75f).SetUpdate(true).OnUpdate(() =>
                {
                    txtProgress.text = $"{currentAmout}/{max}";
                });
            }
        }
        else
        {
            currentAmout = amount;
            fill.sizeDelta = new Vector2((float)amount / max * slider.sizeDelta.x, slider.sizeDelta.y);
            if (txtProgress != null)
                txtProgress.text = $"{amount}/{max}";
        }
    }


}
