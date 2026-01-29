namespace Game.Gameplay.GrillBoard.Mechanic
{
    using System.Linq;
    using Item;
    using Game.Scripts.Level;
    using UnityEngine;

    public class NormalGrillMechanic : ALayeredGrillMechanic
    {
        private static NormalGrillBoardView _cachedGrillPrefab;

        private NormalGrillBoardView _viewInstance;
        private const int DefaultItemPerLayer = 3;

        public NormalGrillMechanic(GrillData data) : base(data, DefaultItemPerLayer)
        {
        }

        public override ABaseGrillBoardView CreateView(Transform rootTransform, bool isOnRow)
        {
            if (_cachedGrillPrefab == null)
            {
                _cachedGrillPrefab = Resources.Load<NormalGrillBoardView>("GrillBoards/Normal");
            }

            if (_cachedGrillPrefab == null)
            {
                return null;
            }

            _viewInstance = GameManagerLucNN.ins.Rent(_cachedGrillPrefab.gameObject, rootTransform).GetComponent<NormalGrillBoardView>();
            _viewInstance.name = $"NormalGrillMechanic_{_data.position.x}_{_data.position.y}";
            _viewInstance.transform.localPosition = Vector3.zero;
            SetLayeredView(_viewInstance);
            return _viewInstance;
        }
        public override bool CanReceiveItem(ABaseItemController item, GrillBoardController controller) => controller.HasAvailableSlot;

        public override bool CheckCanCollectItem(GrillBoardController controller)
        {
            if (controller.Items.Any(x => x == null)) return false;
            if (controller.Items.Any(x => !x.CanCollect)) return false;
            return controller.Items[0].ItemId == controller.Items[1].ItemId && controller.Items[1].ItemId == controller.Items[2].ItemId;
        }

        public override bool ShouldNotifyOutOfGrills => true;
    }
}