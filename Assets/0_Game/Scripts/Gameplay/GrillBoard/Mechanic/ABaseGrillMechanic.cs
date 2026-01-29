namespace Game.Gameplay.GrillBoard.Mechanic
{
    using System;
    using System.Collections.Generic;
    using Item;
    using Game.Manager.ItemStorage;
    using Game.Scripts.Level;
    using UnityEngine;

    public abstract class ABaseGrillMechanic
    {
        protected readonly GrillData _data;
        protected readonly string _grillBoardId;
        protected readonly ItemStorageService _itemStorage;

        protected ABaseGrillMechanic(GrillData data)
        {
            _data = data;
            _grillBoardId = GenerateGrillBoardId(data);
            _itemStorage = ItemStorageService.Instance;
        }

        private string GenerateGrillBoardId(GrillData data)
        {
            return $"Grill_{data.position.x}_{data.position.y}_{EffectedBySpawnStrategy.ToString()}";
        }

        public string GrillBoardId => _grillBoardId;
        public Action onForceCheckCollectItem;
        public List<ABaseItemController> Items { get; set; }
        public abstract ABaseGrillBoardView CreateView(Transform rootTransform, bool isOnRow);
        public abstract void InitializeItems(List<ItemData> itemDataList, GrillBoardController controller);

        public virtual bool CanReceiveItem(ABaseItemController item, GrillBoardController controller) => true;
        public virtual bool CanReleaseItem(ABaseItemController item, GrillBoardController controller) => true;
        public virtual bool CheckCanCollectItem(GrillBoardController controller) => true;
        public virtual void OnGrillBoardEmpty(GrillBoardController controller, bool isNow = true) { }
        public virtual bool IsGrillMechanic() => true;
        public virtual bool IsInteractable() => true;

        public virtual void Reset() { }

        protected virtual float GetReceiveDelay(int index) => 0.6f + index * 0.1f;

        protected virtual bool EffectedBySpawnStrategy
        {
            get
            {
                if (_data.mechanicData.mechanicType == MechanicType.SingleGrill ||
    _data.mechanicData.mechanicType == MechanicType.CountdownGrill ||
    _data.mechanicData.mechanicType == MechanicType.UnlockGrill)
                {
                    return false;
                }

                return true;
            }
        }
    }
}