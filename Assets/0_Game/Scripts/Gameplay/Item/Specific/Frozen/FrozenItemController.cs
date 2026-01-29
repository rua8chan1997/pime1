namespace Game.Gameplay.Item.Specific.Frozen
{
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Gameplay.Item.Specific.Normal;
    using Game.Scripts.Level;
    using UnityEngine;

    public class FrozenItemController : NormalItemController
    {
        private FrozenItemMechanic _mechanic;
        private FrozenItemView     _view;
        private int                _remainingCount;

        public FrozenItemController(ItemData data, ABaseItemMechanic mechanic, BaseItemView view) : base(data, mechanic, view)
        {
            _mechanic       = Mechanic as FrozenItemMechanic;
            _view           = view as FrozenItemView;
            _remainingCount = 3;
        }

        public override void Active()
        {
            base.Active();
            GameEvent<ItemMatchedSignal>.Register(GameEventConst.ITEM_MATCHED,OnItemMatch, _view);
        }

        public override void Dispose()
        {
            GameEvent<ItemMatchedSignal>.Unregister(GameEventConst.ITEM_MATCHED,OnItemMatch, _view);
            _remainingCount = 3;
            base.Dispose();
        }

        private void OnItemMatch(ItemMatchedSignal signal)
        {
            _remainingCount--;
            _view.OnProcess(_remainingCount);
            if (_remainingCount == 0)
            {
                _mechanic.Melt();
                _view.MeltComplete(Container.CheckToCollectItem);
            }
        }
    }
}