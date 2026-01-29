namespace Game.Gameplay.RequirementQueue
{
    using System;
    using Game.Scripts.Level;

    [Serializable]
    public class RequirementSlotData
    {
        public int             itemId;
        public RequirementType requirementType;
        public MechanicData    mechanicData;
    }

    public enum RequirementType
    {
        Normal = 0,
        Ads    = 1,
    }
}