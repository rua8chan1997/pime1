namespace Game.Gameplay.RequirementQueue
{
    using Game.Gameplay.Collecting;
    using Game.Gameplay.Utilities;
    using UnityEngine;
    using System;

    public class RequirementSlotMechanic : IRequirementSlotMechanic
    {
        public string MechanicName => "NormalRequirement";
        public ISlotView View { get; protected set; }
        protected RequirementSlotView RequirementSlotView => View as RequirementSlotView;

        private Action _onReceiveComplete;

        public RequirementSlotMechanic(RequirementSlotData slotData, Transform parent, Action onReceiveComplete)
        {
            _onReceiveComplete = onReceiveComplete;
            View = CreateView(slotData, parent);
            if (RequirementSlotView != null)
            {
                RequirementSlotView.onReceiveComplete += _onReceiveComplete;
            }
        }

        public virtual bool CanCollectItem(IRequirementSlot requirementSlot, RequirementSlotData data)
        {
            return true;
        }

        public virtual void CollectItem(IRequirementSlot slot, RequirementSlotData requirement)
        {
            // Normal requirement logic
        }

        public virtual void Reset()
        {
            if (RequirementSlotView != null && RequirementSlotView.gameObject)
            {
                _onReceiveComplete = null;
                RequirementSlotView.Reset();
                View.Transform.SetParent(null);
                
                try
                {
                    GameManagerLucNN.ins.Return(RequirementSlotView.gameObject);
                }
                catch (System.Exception e)
                {
                    UnityEngine.Debug.LogWarning($"Failed to return requirement slot view to pool: {RequirementSlotView.gameObject.name}. Error: {e.Message}");
                }
            }
        }

        protected virtual RequirementSlotView CreateView(RequirementSlotData slotData, Transform parent)
        {
            var view = GameManagerLucNN.ins.Rent(AssetLoadingManager.GetPrefab("RequirementSlot/RequirementSlot"), parent).GetComponent<RequirementSlotView>();
            view.Init(slotData);
            return view;
        }
    }
}