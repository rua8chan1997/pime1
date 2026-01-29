using UnityEngine;

public class HoldOnLoseReason : HoldOnItemBase
{
    [SerializeField] private string _loseId;
    public override bool CanHold()
    {
        Debug.Log("HoldOnLoseReason.CanHold() " + _loseId + " " + LoseReason );
        return _loseId.Equals(LoseReason);
    }
}   