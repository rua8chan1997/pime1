using Falcon.Modules.UI.Reward.Runtime;
using Spine.Unity;
using UnityEngine;

public class FoodieChestEntry : EntryChestAnimation
{
    [SerializeField] private SkeletonGraphic skeletonGraphic;

    public override void Idle() { }

    public override void Open() { skeletonGraphic.AnimationState.SetAnimation(0, "open", false); }

    public override void Spawn() { this.transform.localScale = Vector3.zero; }

    public override void Ready() { skeletonGraphic.AnimationState.SetAnimation(0, "idle", true); }
}