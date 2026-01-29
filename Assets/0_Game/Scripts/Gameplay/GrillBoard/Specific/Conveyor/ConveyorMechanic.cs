namespace Game.Gameplay.GrillBoard.Mechanic
{
    using Game.Gameplay.Item;
    using Game.Gameplay.Utilities;
    using Game.Scripts.Level;
    using UnityEngine;

    public class ConveyorMechanic : ABaseGrillMechanic
    {        
        public ConveyorMechanic(GrillData data) : base(data)
        {
        }

        public override void Reset()
        {
            // No state to reset
        }

        public override ABaseGrillBoardView CreateView(Transform rootTransform, bool isOnRow)
        {
            var view = GameManagerLucNN.ins.Rent(AssetLoadingManager.GetPrefab("GrillBoards/Conveyor"), rootTransform).GetComponent<ConveyorView>();
            view.transform.localPosition = Vector3.zero;
            view.SpawnSlots(_data.listItems.Count, isOnRow);
            view.Initialize(isOnRow);
            return view;
        }

        public override void InitializeItems(System.Collections.Generic.List<ItemData> itemDataList, GrillBoardController controller)
        {
            for (int i = 0; i < itemDataList.Count; i++)
            {
                var itemData = itemDataList[i];
                if (itemData.itemId < 0) continue;
                var item = ItemFactory.CreateItem(itemData);
                controller.ReceiveItemAtIndex(item, i);
            }
        }

        public override bool CanReceiveItem(ABaseItemController item, GrillBoardController controller)
        {
            // Allow receiving item if it's returning to its previous container (this conveyor).
            return item.PrevContainer == null || item.PrevContainer == controller;
        }

        public override bool CheckCanCollectItem(GrillBoardController controller)
        {
            return false;
        }
    }
}