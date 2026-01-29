namespace Game.Gameplay.Utilities
{
    using System;
    using BoardItem;
    using BoardItem.Specific;
    using GrillBoard;
    using GrillBoard.Mechanic;
    using Item;
    using Item.Specific;
    using Item.Specific.Frozen;
    using Item.Specific.Hidden;
    using Item.Specific.Normal;
    using Item.Specific.Rock;
    using RequirementQueue;
    using RequirementQueue.Specific;
    using WaitingQueue;
    using Game.Scripts.Level;
    using UnityEngine;

    public static class GameplayFactory
    {
        // From ItemFactory
        public static ABaseItemMechanic CreateItemMechanic(ItemData data)
        {
            switch (data.mechanicData.mechanicType)
            {
                case MechanicType.Normal:
                    return new NormalItemMechanic();
                case MechanicType.HiddenItem:
                    return new HiddenItemMechanic();
                case MechanicType.Pestle:
                    return new RockItemMechanic();
                case MechanicType.Frozen:
                    return new FrozenItemMechanic();
                default:
                    throw new Exception("Item mechanic type not implemented.");
            }
        }

        public static ABaseItemController CreateItemController(ItemData data, ABaseItemMechanic mechanic, BaseItemView view)
        {
            switch (data.mechanicData.mechanicType)
            {
                case MechanicType.Normal:
                    return new NormalItemController(data, mechanic, view);
                case MechanicType.HiddenItem:
                    return new HiddenItemController(data, mechanic, view);
                case MechanicType.Pestle:
                    return new RockItemController(data, mechanic, view);
                case MechanicType.Frozen:
                    return new FrozenItemController(data, mechanic, view);
                default:
                    throw new Exception("Item mechanic type not implemented.");
            }
        }

        // From GrillBoardController
        public static ABaseGrillMechanic CreateGrillBoardMechanic(GrillData data)
        {
            switch (data.mechanicData.mechanicType)
            {
                case MechanicType.Normal:
                    return new NormalGrillMechanic(data);
                case MechanicType.UnlockGrill:
                    return new UnlockGrillMechanic(data);
                case MechanicType.CountdownGrill:
                    return new CountDownGrillMechanic(data);
                case MechanicType.SingleGrill:
                    return new SingleGrillMechanic(data);
                case MechanicType.AdsGrill:
                    return new AdsGrillMechanic(data);
                case MechanicType.WoodenTray:
                    return new WoodenTrayMechanic(data);
                case MechanicType.AutoGrill:
                    return new AutoGrillMechanic(data);
                case MechanicType.Conveyor:
                    return new ConveyorMechanic(data);
                default:
                    throw new NotImplementedException($"Mechanic type {data.mechanicData.mechanicType} not implemented.");
            }
        }

        // From GrillsContainer
        public static ABaseGrillContainerMechanic CreateGrillsContainerMechanic(GrillRowColumn data, Transform rootParent, bool isARow = false)
        {
            switch (data.mechanicData.mechanicType)
            {
                case MechanicType.Normal:
                    return new NormalGrillsMechanic(data, rootParent, isARow);
                case MechanicType.MoveGrill:
                    return new MoveGrillsMechanic(data, rootParent, isARow);
                case MechanicType.DropGrill:
                    return new DropGrillsMechanic(data, rootParent, isARow);
                default:
                    throw new NotImplementedException();
            }
        }

        // From RequirementSlot
        public static IRequirementSlotMechanic CreateRequirementSlotMechanic(RequirementSlotData data, Transform parent, Action onReceiveComplete)
        {
            switch (data.requirementType)
            {
                case RequirementType.Normal:
                    return new RequirementSlotMechanic(data, parent, onReceiveComplete);
                case RequirementType.Ads:
                    return new AdsRequirementSlotMechanic(data, parent, onReceiveComplete);
                default:
                    throw new NotImplementedException();
            }
        }

        // From WaitingSlotsManager
        public static WaitingSlotMechanic CreateWaitingSlotMechanic(SlotData slotData, Transform parent)
        {
            switch (slotData.mechanicData.mechanicType)
            {
                case MechanicType.Normal:
                    return new WaitingSlotMechanic(slotData, parent);
                case MechanicType.AdsSlot:
                    return new AdsWaitingSlotMechanic(slotData, parent);
                default:
                    throw new NotImplementedException();
            }
        }
    }
}