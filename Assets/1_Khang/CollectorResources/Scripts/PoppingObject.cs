using DG.Tweening;
using System;

//using Khang.Shared;
using System.Collections.Generic;
using UnityEngine;

public class PoppingObject : MonoBehaviour
{
    [SerializeField] private float poppingDuration = 0.375f;
    [SerializeField] private float poppingScale = 1.2f;
    [SerializeField] private AnimationCurve poppingCurve;
    [SerializeField] private GameObject vfx;
    [SerializeField] private bool showFx = true;
    private Sequence _playPoppingSeq;

    public float PoppingDuration => poppingDuration;
    
    public void PlayPopping(Action onComplete = null)
    {
        if (_playPoppingSeq != null && _playPoppingSeq.IsActive() && _playPoppingSeq.IsPlaying())
        {
            onComplete?.Invoke();
            return;
        }
        _playPoppingSeq?.Kill();
        _playPoppingSeq = DOTween.Sequence();
        transform.localScale = Vector3.one;
        _playPoppingSeq
            .Insert(0, transform.DOScale(poppingScale, poppingDuration).SetEase(poppingCurve))
            .SetUpdate(true)
            .OnComplete(() =>
            {
                onComplete?.Invoke();
                //if (showFx && vfx != null)
                //{
                //    vfx.Play();
                //}
            })
            ;
    }
#if UNITY_EDITOR
    [Header("Test")]
    public bool Test = false;
    private void OnValidate()
    {
        if (Test)
        {
            Test = false;
            PlayPopping();
        }
    }
#endif
}
