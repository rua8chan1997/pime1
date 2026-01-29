namespace Game.Gameplay.RequirementQueue
{
    using System;
    using Game.Gameplay.Collecting;
    using Game.Scripts.Level;

    public interface IRequirementSlot : ISlot
    {
        int                 SlotId              { get; }
        bool                IsCollected         { get; set; }
        bool                IsPopping           { get; set; }
        RequirementSlotData RequirementSlotData { get; set; }
        MechanicData        MechanicData        { get; set; }

        public event Action<IRequirementSlot> OnRequirementReceived;
        public event Action<RequirementSlotData> OnRequirementCleared;

    }

    public interface IRequirementSlotMechanic
    {
        string    MechanicName { get; }
        ISlotView View         { get; }
        bool      CanCollectItem(IRequirementSlot requirementSlot, RequirementSlotData data);
        void      CollectItem(IRequirementSlot requirementSlot, RequirementSlotData data);
        void      Reset();
    }
}