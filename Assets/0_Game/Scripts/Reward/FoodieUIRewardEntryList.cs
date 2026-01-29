namespace Game.UI.Reward
{
    using System;
    using DG.Tweening;
    using Falcon.Modules.UI.Reward.Runtime;
    using Spine.Unity;
    using UnityEngine;

    public class FoodieUIRewardEntryList : UIRewardEntryList
    {
        [SerializeField] private SkeletonGraphic _quitTitleSkeletonGraphic;
        [SerializeField] private GameObject      _lockAction;

        private void OnEnable()
        {
            PlayLoseAnim();
        }

        private void PlayLoseAnim()
        {
            if (_quitTitleSkeletonGraphic != null)
            {
                _quitTitleSkeletonGraphic.gameObject.SetActive(false);
                _lockAction.gameObject.SetActive(true);
                onShowCompleteAction += () =>
                {
                    _quitTitleSkeletonGraphic.gameObject.SetActive(true);
                    Spine.TrackEntry trackEntry = _quitTitleSkeletonGraphic.AnimationState.SetAnimation(0, "appear", false);

                    if (this.gameObject.activeInHierarchy)
                    {
                        DOVirtual.DelayedCall(1, () =>
                        {
                            // if (!AudioManager.IsNull)
                            //     AudioManager.Instance.Play(AudioManager.SoundName.Ting);
                        });
                    }

                    trackEntry.Complete += (entry) =>
                    {
                        _lockAction.SetActive(false);
                        _quitTitleSkeletonGraphic.AnimationState.SetAnimation(0, "idle", true);
                    };
                };
            }
        }
    }
}