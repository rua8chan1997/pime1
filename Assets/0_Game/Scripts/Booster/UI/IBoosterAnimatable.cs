namespace Game
{
    using DG.Tweening;
    using UnityEngine;

    public interface IBoosterAnimatable
    {
        GameObject GameObject { get; }
        Sequence ShowAnimation();
        Sequence UseAnimation();
        Sequence HideAnimation();
    }
}

