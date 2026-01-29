using UnityEngine;

public class HoldOnLostLives : HoldOnItemBase
{
    [SerializeField] private bool autoLost = true;
    public override bool CanHold()
    {
        // return LivesManager.LiveInCache || autoLost;
        return true;
    }
}
