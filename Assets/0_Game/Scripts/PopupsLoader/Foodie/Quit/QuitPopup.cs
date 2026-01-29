using _1_An_Assets.Script.Utilities.Popup;
using System;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class QuitPopup : PopupView<QuitPopupModel>
{
    [SerializeField] private Button          _homeButton;
    [SerializeField] private Button          _retryButton;
    //[SerializeField] private SkeletonGraphic _quitTitleSkeletonGraphic;
    //[SerializeField] private GameObject      _lockAction;
    
    public event Action OnReturnHomeButtonClick;
    public event Action OnRetryButtonClick;

    protected override void Awake()
    {
        base.Awake();
        _homeButton.onClick.RemoveAllListeners();
        _homeButton.onClick.AddListener(() => OnReturnHomeButtonClick?.Invoke());

        _retryButton.onClick.RemoveAllListeners();
        _retryButton.onClick.AddListener(() => OnRetryButtonClick?.Invoke());
    }

    public override void OnShow(QuitPopupModel model)
    {
        base.OnShow();
        Debug.Log("lose");
        //AudioManager.Instance.PlaySound(AudioManager.SoundName.Level_Lose);
        //PlayLoseAnim();
    }

    public void PlayQuitAnimation(Action onComplete) { onComplete?.Invoke(); }

    // private void PlayLoseAnim()
    // {
    //     if (_quitTitleSkeletonGraphic != null)
    //     {
    //         _quitTitleSkeletonGraphic.gameObject.SetActive(false);
    //         onShowCompleteAction += () =>
    //         {
    //             _quitTitleSkeletonGraphic.gameObject.SetActive(true);
    //             Spine.TrackEntry trackEntry = _quitTitleSkeletonGraphic.AnimationState.SetAnimation(0, "appear", false);
    //
    //             if (this.gameObject.activeInHierarchy)
    //             {
    //                 DOVirtual.DelayedCall(1, () =>
    //                 {
    //                     // if (!AudioManager.IsNull)
    //                     //     AudioManager.Instance.Play(AudioManager.SoundName.Ting);
    //                 });
    //             }
    //
    //             trackEntry.Complete += (entry) =>
    //             {
    //                 _lockAction.SetActive(false);
    //                 _quitTitleSkeletonGraphic.AnimationState.SetAnimation(0, "idle", true);
    //             };
    //         };
    //     }
    // }
}