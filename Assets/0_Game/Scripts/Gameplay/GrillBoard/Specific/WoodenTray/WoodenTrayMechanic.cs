namespace Game.Gameplay.GrillBoard.Mechanic
{
    using Game.Gameplay.Item;
    using Game.Gameplay.Utilities;
    using Game.Scripts.Level;
    using UnityEngine;

    public class WoodenTrayMechanic : ALayeredGrillMechanic
    {
        private static WoodenTrayView cachedGrillPrefab;
        private const int defaultItemPerLayer = 3;

        private WoodenTrayView _viewInstance;

        public WoodenTrayMechanic(GrillData data) : base(data, defaultItemPerLayer) { }

        public override ABaseGrillBoardView CreateView(Transform rootTransform, bool isOnRow)
        {
            if (cachedGrillPrefab == null)
            {
                cachedGrillPrefab = Resources.Load<WoodenTrayView>("GrillBoards/WoodenTray");
            }

            if (cachedGrillPrefab == null)
            {
                return null;
            }

            _viewInstance = GameManagerLucNN.ins.Rent(cachedGrillPrefab.gameObject, rootTransform).GetComponent<WoodenTrayView>();
            _viewInstance.name = $"WoodenTray_{_data.position.x}_{_data.position.y}";
            _viewInstance.transform.localPosition = Vector3.zero;
            SetLayeredView(_viewInstance);
            return _viewInstance;
        }

        public override bool CanReceiveItem(ABaseItemController item, GrillBoardController controller) => controller.HasAvailableSlot;

        public override bool CheckCanCollectItem(GrillBoardController controller) => false;

        public override bool IsGrillMechanic() => false;
    }
}

