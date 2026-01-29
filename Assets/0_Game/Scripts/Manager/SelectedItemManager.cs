using Game.Gameplay.GrillBoard;

namespace Game.Gameplay.Manager
{
    using Falcon.Helpers.EventBus;
    using Events;
    using Item;
    using Utilities;
    using UnityEngine;
    using UnityEngine.EventSystems;

    public class SelectedItemManager
    {
        public static SelectedItemManager Instance { get; private set; }

        private ABaseItemController _selectedItem;
        private bool _ignoreNextBoardClick;

        public SelectedItemManager()
        {
            Instance = this;
            
            GameEvent<GrillBoardClickedSignal>.Register(
                GameEventConst.GRILL_BOARD_CLICKED, 
                OnGrillBoardClicked, 
                null);
        }

        public void Dispose()
        {
            GameEvent<GrillBoardClickedSignal>.Unregister(
                GameEventConst.GRILL_BOARD_CLICKED, 
                OnGrillBoardClicked, 
                null);
            
            Instance = null;
        }

        private void OnGrillBoardClicked(GrillBoardClickedSignal signal)
        {
            HandleGrillBoardClicked(signal.Container, signal.EventData);
        }

        public void HandleItemBeginDrag(ABaseItemController itemToBeginDrag)
        {
            if (!InteractionBlocker.Instance.CanInteract(itemToBeginDrag)) return;
            
            if (_selectedItem != null && _selectedItem != itemToBeginDrag)
            {
                DeselectCurrentItem();
                SelectNewItem(itemToBeginDrag);
            }
            else if (_selectedItem == null)
            {
                SelectNewItem(itemToBeginDrag);
            }
        }

        public void HandleItemEndDrag(ABaseItemController itemToEndDrag)
        {
            if (_selectedItem != null)
            {
                DeselectCurrentItem();
            }
        }

        public void HandleGrillBoardClicked(IItemContainer targetGrill, PointerEventData eventData)
        {
            if (_ignoreNextBoardClick)
            {
                _ignoreNextBoardClick = false;
                return;
            }
            if (_selectedItem == null) return;
            if (!InteractionBlocker.Instance.CanInteract(_selectedItem)) return;

            var sourceGrill = _selectedItem.Container;

            if (targetGrill == null || sourceGrill == null) return;

            if (sourceGrill == targetGrill)
            {
                if (TryMoveWithinSameGrill(targetGrill, eventData))
                {
                    _selectedItem.ItemViewInstance.SetSelectedVisual(false);
                    _selectedItem = null;
                }
                return;
            }

            var targetPosition = ResolveWorldPosition(eventData, _selectedItem.ItemViewInstance.transform.position);

            if (targetGrill.ReceiveItem(targetPosition, _selectedItem, new MoveData(duration: 0.2f)))
            {
                sourceGrill.ReleaseItem(_selectedItem);
                (sourceGrill as GrillBoardController)?.ForceUpdateLayerQueue(true);
                _selectedItem.ItemViewInstance.SetSelectedVisual(false);
                _selectedItem = null;
            }
        }

        public void SelectNewItem(ABaseItemController itemToSelect)
        {
            _selectedItem = itemToSelect;
            _selectedItem.ItemViewInstance.SetSelectedVisual(true);
        }

        private void DeselectCurrentItem()
        {
            if (_selectedItem == null) return;
            _selectedItem.ItemViewInstance.SetSelectedVisual(false);
            _selectedItem = null;
        }

        public void ForceDeselect()
        {
            DeselectCurrentItem();
        }

        public void NotifyItemPointerDown()
        {
            _ignoreNextBoardClick = true;
        }

        private bool TryMoveWithinSameGrill(IItemContainer grill, PointerEventData eventData)
        {
            if (!grill.ReleaseItem(_selectedItem)) return false;

            var targetPosition = ResolveWorldPosition(eventData, _selectedItem.ItemViewInstance.transform.position);

            if (grill.ReceiveItem(targetPosition, _selectedItem, new MoveData(duration: 0.1f, curve: DG.Tweening.Ease.Linear)))
            {
                return true;
            }

            _selectedItem.ForceReturnToPrevSlot = true;
            grill.ReceiveItem(_selectedItem, new MoveData(duration: 0));
            return false;
        }

        private Vector3 ResolveWorldPosition(PointerEventData eventData, Vector3 fallback)
        {
            if (eventData == null) return fallback;

            if (eventData.pointerCurrentRaycast.module != null)
            {
                var worldPos = eventData.pointerCurrentRaycast.worldPosition;
                if (worldPos != Vector3.zero || eventData.pointerCurrentRaycast.gameObject != null)
                {
                    worldPos.z = fallback.z;
                    return worldPos;
                }
            }

            if (Camera.main != null)
            {
                var screenPoint = new Vector3(eventData.position.x, eventData.position.y, Camera.main.WorldToScreenPoint(fallback).z);
                var worldPos = Camera.main.ScreenToWorldPoint(screenPoint);
                worldPos.z = fallback.z;
                return worldPos;
            }

            return fallback;
        }
    }
}
