namespace Game.Gameplay.Item.Action
{
    using Game.Gameplay.Base;
    using Game.Gameplay.Utilities;
    using UnityEngine.EventSystems;
    using UnityEngine;

    public class GrillAction : ABaseItemAction, IItemBeginDrag
    {
        private ABaseItemController _controller;
        private MoveData            _data;
        private bool                _checkFlag;
        private Vector3             _targetPosition;
        private bool                _hasTargetPosition;

        public GrillAction(ABaseItemController controller) : base(controller)
        {
            _controller = GetController<ABaseItemController>();
            _data       = new MoveData();
        }

        public GrillAction(ABaseItemController controller, bool checkFlag) : base(controller)
        {
            _controller = GetController<ABaseItemController>();
            _checkFlag  = checkFlag;
        }

        public GrillAction(ABaseItemController controller, MoveData resetPosData) : base(controller)
        {
            _controller = GetController<ABaseItemController>();
            _data       = resetPosData;
        }

        public GrillAction(ABaseItemController controller, Vector3 targetPosition, MoveData resetPosData) : base(controller)
        {
            _controller         = GetController<ABaseItemController>();
            _targetPosition     = targetPosition;
            _hasTargetPosition  = true;
            _data               = resetPosData;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!_controller.Mechanic.CanInteract()) return;
            _controller.PrevContainer = _controller.Container;
            if (_controller.Container.ReleaseItem(_controller))
                _controller.ChangeAction(new OnHoldAction(_controller));
        }

        public override void StartAction()
        {
            base.StartAction();
            if (!_checkFlag)
            {
                if (_hasTargetPosition)
                {
                    _controller.Container?.ReceiveItem(_targetPosition, _controller, _data);
                }
                else
                {
                    _controller.Container?.ReceiveItem(_controller, new MoveData(duration: 0.2f));
                }
            }
            _controller.IsActive = _controller.Container?.IsInteractable ?? true;
        }
    }
}