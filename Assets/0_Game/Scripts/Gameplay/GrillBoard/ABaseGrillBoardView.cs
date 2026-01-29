namespace Game.Gameplay.GrillBoard
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using DG.Tweening;
    using Falcon.Helpers.EventBus;
    using Events;
    using Item;
    using Utilities;
    using Spine.Unity;
    using UnityEngine;
    using UnityEngine.EventSystems;

    [RequireComponent(typeof(BoxCollider2D))]
    public abstract class ABaseGrillBoardView : MonoBehaviour, IGrillAdapter, IPointerClickHandler
    {
        [SerializeField] protected SkeletonAnimation _skeletonAnimation;
        [SerializeField] protected Transform[] _slots;
        [SerializeField] protected SpriteRenderer _spriteRenderer;
        [SerializeField] private GameObject _smokeFx;
        [SerializeField] private float _minSmokeInterval = 20f;
        [SerializeField] private float _maxSmokeInterval = 30f;
        [SerializeField] private float _smokeProbability = 0.2f;

        private OnSkeletonAnimationComplete _grillFx;
        protected int _maxSlots;
        private BoxCollider2D _collider;
        private int _cachedLayer;
        private int _cachedLayerID;
        private MeshRenderer _meshRenderer;
        private Coroutine _smokeIntervalCoroutine;

        private readonly Dictionary<int, BaseItemView> _itemViews = new Dictionary<int, BaseItemView>();

        public int MaxSlots
        {
            get
            {
                if (_maxSlots == 0)
                {
                    _maxSlots = _slots.Length;
                }

                return _maxSlots;
            }
        }

        public IItemContainer Container { get; set; }
        public Transform[] Slots => _slots;

        private void Awake()
        {
            _maxSlots = _slots.Length;
            _collider = GetComponent<BoxCollider2D>();
            _collider.isTrigger = true;

            if (_spriteRenderer != null)
            {
                _cachedLayer = _spriteRenderer.sortingOrder;
                _cachedLayerID = _spriteRenderer.sortingLayerID;
            }

            if (_skeletonAnimation != null)
            {
                _meshRenderer = _skeletonAnimation.GetComponent<MeshRenderer>();
                _cachedLayer = _meshRenderer.sortingLayerID;
                _cachedLayerID = _meshRenderer.sortingLayerID;
            }
        }

        private void OnEnable()
        {
            _skeletonAnimation?.AnimationState.SetAnimation(0, "animation", true);
            StartSmokeInterval();
        }

        private void OnDisable()
        {
            StopSmokeInterval();
        }

        public (bool, int) ReceiveItem(BaseItemView item, Action<int> onComplete = null)
        {
            if (!TryAcquireSlot(-1, item.transform.position, out int nearestSlotIndex))
            {
                return (false, -1);
            }

            return PlaceItem(item, nearestSlotIndex, onComplete);
        }

        public (bool, int) ReceiveItem(Vector3 targetPosition
            , BaseItemView item
            , MoveData data
            , bool isPlayFx = true
            , Action<int> onComplete = null)
        {
            if (!TryAcquireSlot(-1, targetPosition, out int nearestSlotIndex))
            {
                return (false, -1);
            }

            return PlaceItem(item, nearestSlotIndex, data, isPlayFx, onComplete);
        }

        public (bool, int) ReceiveItem(BaseItemView item
            , MoveData data
            , bool isPlayFx = true
            , Action<int> onComplete = null)
        {
            if (!TryAcquireSlot(-1, item.transform.position, out int nearestSlotIndex))
            {
                return (false, -1);
            }

            return PlaceItem(item, nearestSlotIndex, data, isPlayFx, onComplete);
        }

        public (bool, int) ReceiveItemAtIndex(BaseItemView item, int index, Action<int> onComplete = null)
        {
            if (!TryAcquireSlot(index, Vector3.zero, out int reservedIndex))
            {
                return (false, -1);
            }

            return PlaceItem(item, reservedIndex, onComplete);
        }

        public (bool, int) ReceiveItemAtIndex(BaseItemView item
            , int index
            , MoveData data
            , bool isPlayFx = true
            , Action<int> onComplete = null)
        {
            if (!TryAcquireSlot(index, Vector3.zero, out int reservedIndex))
            {
                return (false, -1);
            }

            return PlaceItem(item, reservedIndex, data, isPlayFx, onComplete);
        }

        public (bool, int) Release(BaseItemView item)
        {
            int itemIndex = GetItemIndex(item);
            if (itemIndex == -1) return (false, -1);
            _itemViews.Remove(itemIndex);
            return (true, itemIndex);
        }

        public virtual bool HasAvailableSlot() { return GetNearestAvailableSlot(Vector3.zero) != -1; }

        public void Clear() { _itemViews.Clear(); }

        public virtual void Reset() { Clear(); }

        private int GetItemIndex(BaseItemView item)
        {
            foreach (var i in _itemViews)
            {
                if (i.Value == item) return i.Key;
            }

            return -1;
        }

        private int GetNearestAvailableSlot(Vector3 itemPosition)
        {
            int nearestSlotIndex = -1;
            float nearestDistance = float.MaxValue;

            for (int i = 0; i < _slots.Length; i++)
            {
                if (_itemViews.ContainsKey(i)) continue;

                Vector3 slotPosition = _slots[i].position;
                float distance = Vector3.Distance(new Vector3(slotPosition.x, slotPosition.y, 0)
                    , new Vector3(itemPosition.x, itemPosition.y, 0));

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestSlotIndex = i;
                }
            }

            return nearestSlotIndex;
        }

        private bool TryAcquireSlot(int requestedIndex, Vector3 referencePosition, out int slotIndex)
        {
            if (requestedIndex >= 0)
            {
                if (requestedIndex >= _slots.Length || _itemViews.ContainsKey(requestedIndex))
                {
                    slotIndex = -1;
                    return false;
                }

                slotIndex = requestedIndex;
                return true;
            }

            slotIndex = GetNearestAvailableSlot(referencePosition);
            return slotIndex != -1;
        }

        private (bool, int) PlaceItem(BaseItemView item, int slotIndex, Action<int> onComplete = null)
        {
            var targetSlot = _slots[slotIndex];
            item.transform.DOKill(true);
            item.transform.SetParent(targetSlot);
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;
            item.PivotPosition = targetSlot.position;
            item.SetOrderLayer(slotIndex);

            _itemViews.Add(slotIndex, item);
            onComplete?.Invoke(slotIndex);
            return (true, slotIndex);
        }

        private (bool, int) PlaceItem(BaseItemView item
            , int slotIndex
            , MoveData data
            , bool isPlayFx = true
            , Action<int> onComplete = null)
        {
            var targetSlot = _slots[slotIndex];
            item.transform.DOKill(true);
            item.IsReceiving = true;
            item.transform.SetParent(targetSlot);
            item.PivotPosition = targetSlot.position;

            var seq = DOTween.Sequence();
            seq.Insert(0, item.transform.DOScale(data.scale, data.duration));
            seq.Insert(0, item.transform.DOLocalRotate(Vector3.zero, data.duration));
            seq.Insert(0, item.transform.DOLocalMove(Vector3.zero, data.duration)
                .SetEase(data.curve)
                .OnComplete(() =>
                {
                    item.SetOrderLayer(slotIndex);
                    item.PivotPosition = targetSlot.position;
                    item.IsReceiving = false;
                    item.ResetLayer();
                    if (isPlayFx) item.PlayGrillFxComplete();
                }));
            seq.SetDelay(data.delay);
            _itemViews.Add(slotIndex, item);
            seq.OnComplete(() => onComplete?.Invoke(slotIndex));
            return (true, slotIndex);
        }

        public virtual void OnPointerClick(PointerEventData eventData)
        {
            GameEvent<GrillBoardClickedSignal>.Emit(
                GameEventConst.GRILL_BOARD_CLICKED,
                new GrillBoardClickedSignal
                {
                    Container = this.Container,
                    EventData = eventData
                });
        }

        public void FocusToThisBoard()
        {
            foreach (var view in _itemViews)
            {
                view.Value.FocusToThis();
            }

            if (_spriteRenderer != null)
            {
                _cachedLayer = _spriteRenderer.sortingOrder;
                _cachedLayerID = _spriteRenderer.sortingLayerID;
                _spriteRenderer.SetLayer(LayerHelper.ITEM_HIGHLIGHT, 10);
            }

            if (_meshRenderer != null)
            {
                _cachedLayer = _meshRenderer.sortingOrder;
                _cachedLayerID = _meshRenderer.sortingLayerID;
                _meshRenderer.SetLayer(LayerHelper.ITEM_HIGHLIGHT, 10);
            }
        }

        public void FocusToSlot(int slotIndex)
        {
            _itemViews.TryGetValue(slotIndex, out var view);
            view?.FocusToThis();
        }

        public void UnFocusAll()
        {
            foreach (var view in _itemViews)
            {
                view.Value.UnFocus();
            }

            if (_spriteRenderer != null)
            {
                _spriteRenderer.sortingLayerID = _cachedLayerID;
                _spriteRenderer.sortingOrder = _cachedLayer;
            }

            if (_meshRenderer != null)
            {
                _meshRenderer.SetLayer(LayerHelper.DEFAULT_LAYER, -20);
            }
        }

        public virtual void PlayGrillFxComplete(int slotIndex)
        {
            if (_smokeFx != null)
            {
                _grillFx = GameManagerLucNN.ins.Rent(_smokeFx, _slots[slotIndex].position - Vector3.up * 0.5f, Quaternion.identity).GetComponent<OnSkeletonAnimationComplete>();
                _grillFx.transform.localScale = Vector3.one;
                _grillFx.transform.rotation = Quaternion.Euler(0, 0, 0);
                _grillFx?.PlayAnimation();
            }
        }

        private void StartSmokeInterval()
        {
            if (_smokeFx == null) return;
            StopSmokeInterval();
            _smokeIntervalCoroutine = StartCoroutine(SmokeIntervalCoroutine());
        }

        private void StopSmokeInterval()
        {
            if (_smokeIntervalCoroutine != null)
            {
                StopCoroutine(_smokeIntervalCoroutine);
                _smokeIntervalCoroutine = null;
            }
        }

        private IEnumerator SmokeIntervalCoroutine()
        {
            while (true)
            {
                float waitTime = UnityEngine.Random.Range(_minSmokeInterval, _maxSmokeInterval);
                yield return new WaitForSeconds(waitTime);

                if (_itemViews.Count == 0)
                {
                    continue;
                }

                float randomValue = UnityEngine.Random.Range(0f, 1f);
                if (randomValue <= _smokeProbability)
                {
                    List<int> occupiedSlots = new List<int>(_itemViews.Keys);
                    int randomSlotIndex = occupiedSlots[UnityEngine.Random.Range(0, occupiedSlots.Count)];
                    PlayGrillFxComplete(randomSlotIndex);
                }
            }
        }
    }
}