namespace Game.Gameplay.Item.Action
{
    using DG.Tweening;
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Gameplay.Base;
    using Game.Gameplay.Camera;
    using Game.Gameplay.GrillBoard;
    using Game.Gameplay.Utilities;
    using UnityEngine;
    using UnityEngine.EventSystems;

    public class OnHoldAction : ABaseItemAction, IItemDrag, IItemEndDrag, ITrigger2D
    {
        private readonly Camera _mainCamera;

        private ABaseItemController _controller;
        private IItemContainer      _previousContainer;
        private Vector3             _lastDragPosition;

        public OnHoldAction(ABaseItemController controller) : base(controller)
        {
            _controller        = GetController<ABaseItemController>();
            _mainCamera        = CameraController.Instance.MainCamera;
            _previousContainer = controller.Container;
            _controller.ForceReturnToPrevSlot = false;
        }

        public override void StartAction()
        {
            base.StartAction();
            GameEvent<PlayerDragSignal>.Emit(GameEventConst.PLAYER_DRAG);
            _controller.ItemViewInstance.transform.DOKill(true);
            _controller.ItemViewInstance.transform.SetParent(null);
            
            var itemView = _controller.ItemViewInstance;
            if (itemView.IsFocused)
            {
                itemView.SpriteRenderer.SetLayer(LayerHelper.ITEM_HIGHLIGHT, 40);
            }
            else
            {
                itemView.SpriteRenderer.sortingLayerID = SortingLayer.NameToID(LayerHelper.COLLECTED_ITEM_LAYER);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_controller.Mechanic.CanInteract()) return;
            var worldPosition = _mainCamera.ScreenToWorldPoint(eventData.position);
            worldPosition.z =  _controller.ItemViewInstance.transform.position.z;
            _lastDragPosition = worldPosition;
            _controller.ItemViewInstance.transform.position = worldPosition;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            DetectContainer();

            if (_controller.Container != null)
            {
                _controller.ChangeAction(new GrillAction(_controller, _lastDragPosition, new MoveData(curve: Ease.Linear, duration: 0.2f)));
            }
        }

        private void DetectContainer()
        {
            if (_controller.Container == null)
            {
                FindNearestValidContainer();
            }

            if (_controller.Container == null)
            {
                _controller.Container = _previousContainer;
                _controller.ForceReturnToPrevSlot = true;
                return;
            }

            if (!_controller.Container.HasAvailableSlot || !_controller.Container.IsInteractable)
            {
                FindNearestValidContainer();
                
                if (_controller.Container == null || !_controller.Container.HasAvailableSlot || !_controller.Container.IsInteractable)
                {
                    _controller.Container = _previousContainer;
                    _controller.ForceReturnToPrevSlot = true;
                    return;
                }
            }

            _controller.ForceReturnToPrevSlot = false;
        }

        private void FindNearestValidContainer()
        {
            const float searchRadius = 1.0f;
            Collider2D[] colliders = Physics2D.OverlapCircleAll(_lastDragPosition, searchRadius);
            IItemContainer nearestContainer = null;
            float nearestDistance = float.MaxValue;

            foreach (var collider in colliders)
            {
                if (!collider.CompareTag("GrillBoard")) continue;
                
                var grill = collider.GetComponentInParent<IGrillAdapter>();
                var container = grill?.Container;
                
                if (container == null) continue;
                if (!container.HasAvailableSlot) continue;
                if (!container.IsInteractable) continue;

                Vector3 colliderCenter = collider.bounds.center;
                float distance = Vector3.Distance(_lastDragPosition, colliderCenter);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestContainer = container;
                }
            }

            if (nearestContainer != null)
            {
                _controller.Container = nearestContainer;
            }
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("GrillBoard")) return;
            var grill     = other.GetComponentInParent<IGrillAdapter>();
            var container = grill?.Container;
            if (container != null && container.HasAvailableSlot && container.IsInteractable)
            {
                if (_controller.Container == null || _controller.Container == _previousContainer)
                {
                    _controller.Container = container;
                    _controller.ForceReturnToPrevSlot = false;
                }
                else
                {
                    float currentDistance = _controller.Container is GrillBoardController currentGrill 
                        ? Vector3.Distance(_lastDragPosition, currentGrill.View.transform.position)
                        : float.MaxValue;
                    float newDistance = Vector3.Distance(_lastDragPosition, other.transform.position);
                    
                    if (newDistance < currentDistance)
                    {
                        _controller.Container = container;
                        _controller.ForceReturnToPrevSlot = false;
                    }
                }
            }
        }

        public void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("GrillBoard")) return;
            var grill     = other.GetComponentInParent<IGrillAdapter>();
            var container = grill?.Container;
            if (_controller.Container == container)
            {
                _controller.Container = null;
            }
        }
    }
}