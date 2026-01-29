namespace Game.Gameplay.RequirementQueue
{
    using System.Collections.Generic;
    using System.Linq;
    using DG.Tweening;
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Gameplay.Collecting;
    using Game.Gameplay.Item;
    using Game.Scripts.Level;
    using UnityEngine;
    using UnityEngine.UI;

    public class RequirementSlotsManager : IQueueManager
    {
        private readonly Queue<IRequirementSlot> _waitSlots;
        private readonly List<IRequirementSlot>  _currentSlots;
        private readonly List<IRequirementSlot>  _activeSlots;
        private readonly IQueueManager           _waitQueueManager;
        private readonly Transform               _parent;
        private          int                     _totalRequirementCount;
        private          int                     _collectedRequirementCount;

        // Manual horizontal layout settings
        private readonly float    _slotSpacing     = 15f; // Spacing between slots
        private          float    _yAnchorPosition = 90f;
        private readonly float    _tweenDuration   = 0.3f; // Duration for reposition animation
        private          Sequence _repositionSequence;

        public Queue<IRequirementSlot> WaitSlots             => _waitSlots;
        public List<IRequirementSlot>  CurrentSlots          => _currentSlots;
        public int                     TotalRequirements     => _totalRequirementCount;
        public int                     CollectedRequirements => _collectedRequirementCount;

        public event System.Action<int, int> OnRequirementProgressChanged;

        public void RefreshRequirementProgress()
        {
            _collectedRequirementCount += 1;
            OnRequirementProgressChanged?.Invoke(_collectedRequirementCount, _totalRequirementCount);
        }

        public RequirementSlotsManager(SlotList slotListData, Transform parent, IQueueManager waitQueueManager)
        {
            _waitSlots        = new Queue<IRequirementSlot>();
            _currentSlots     = new List<IRequirementSlot>();
            _activeSlots      = new List<IRequirementSlot>();
            _waitQueueManager = waitQueueManager;
            _parent           = parent;
            Initialize(slotListData, parent);
        }

        private void Initialize(SlotList slotListData, Transform parent)
        {
            // Disable HorizontalLayoutGroup if it exists - we'll handle layout manually
            var layoutGroup = parent.GetComponent<HorizontalLayoutGroup>();
            if (layoutGroup != null)
            {
                layoutGroup.enabled = false;
            }

            _totalRequirementCount     = slotListData.listSlots.Count;
            _collectedRequirementCount = 0;
            for (int i = 0; i < slotListData.showedSlots; i++)
            {
                if (i >= slotListData.listSlots.Count) break;

                var slotData        = slotListData.listSlots[i];
                var requirementData = new RequirementSlotData() { itemId = slotData.matchItemId, requirementType = RequirementType.Normal, mechanicData = slotData.mechanicData };
                var newSlot         = new RequirementSlot(slotData.slotId, requirementData, parent);
                (newSlot.View as RequirementSlotView)?.ForcePlayAnimStop();
                _currentSlots.Add(newSlot);
                _activeSlots.Add(newSlot);
            }

            for (int i = slotListData.showedSlots; i < slotListData.listSlots.Count; i++)
            {
                var slotData        = slotListData.listSlots[i];
                var requirementData = new RequirementSlotData() { itemId = slotData.matchItemId, requirementType = RequirementType.Normal, mechanicData = slotData.mechanicData };
                var newSlot         = new RequirementSlot(slotData.slotId, requirementData, parent);
                newSlot.View.Transform.gameObject.SetActive(false);
                _waitSlots.Enqueue(newSlot);
                _activeSlots.Add(newSlot);
            }

            // Position slots immediately without animation on initialization
            RepositionSlots(immediate: true);
        }

        public void CheckMatchSlotOnWaitingAndClaim()
        {
            foreach (var slot in _currentSlots)
            {
                if (slot != null)
                {
                    TryReceiveFoodBoxFromWaitQueue(slot);
                }
            }
        }

        public ISlot GetMatchSlot(int itemId) { return _currentSlots.Find(x => x != null && !x.IsCollected && x.RequirementSlotData.itemId == itemId); }

        public FoodBox MatchBoxOnAnySlot(int itemId) { throw new System.NotImplementedException("Dont need to use this method"); }

        public void ForceRemoveIdNotShow(int id)
        {
            var tempList     = _waitSlots.ToList();
            var slotToRemove = tempList.Find(x => x.RequirementSlotData.itemId == id);
            if (slotToRemove == null) return;

            tempList.Remove(slotToRemove);
            _activeSlots.Remove(slotToRemove);

            if (slotToRemove is RequirementSlot rs)
            {
                rs.Reset();
            }

            _waitSlots.Clear();
            foreach (var slot in tempList)
            {
                _waitSlots.Enqueue(slot);
            }
        }

        public void DistributeSlot(ISlot slot, FoodBox foodBox)
        {
            if (slot is IRequirementSlot requirementSlot)
            {
                requirementSlot.OnRequirementReceived += (receivedSlot) => PopSlot(receivedSlot, foodBox);
                slot.Receive(foodBox);
            }
        }

        public void CollectSlotItems(IRequirementSlot slot, List<ABaseItemController> items)
        {
            if (slot == null || items == null || items.Count == 0) return;
            if (slot.IsCollected) return;

            void OnSlotReceived(IRequirementSlot receivedSlot)
            {
                slot.OnRequirementReceived -= OnSlotReceived;
                PopSlot(receivedSlot);
            }

            slot.OnRequirementReceived += OnSlotReceived;
            slot.Receive(items);
        }
        public List<T> CurrentSlot<T>() where T : ISlot { return _currentSlots.Cast<T>().ToList(); }

        public void Reset()
        {
            // Kill any ongoing reposition animation
            if (_repositionSequence != null && _repositionSequence.IsActive())
            {
                _repositionSequence.Kill();
            }

            foreach (var slot in _activeSlots)
            {
                if (slot is RequirementSlot rs)
                {
                    rs.Reset();
                    if (rs.View.Transform != null && rs.View.Transform.gameObject && rs.View.Transform.gameObject.activeSelf)
                    {
                        try
                        {
                            GameManagerLucNN.ins.Return(rs.View.Transform.gameObject);
                        }
                        catch (System.Exception e)
                        {
                            Debug.LogWarning($"Failed to return requirement slot to pool: {rs.View.Transform.gameObject.name}. Error: {e.Message}");
                        }
                    }
                }
            }

            _activeSlots.Clear();
            _currentSlots.Clear();
            _waitSlots.Clear();
        }

        private void PopSlot(ISlot slot, FoodBox foodBox = null)
        {
            var popSlot = slot as RequirementSlot;
            if (popSlot == null) return;
            bool isNormalRequirement = popSlot.RequirementSlotData != null && popSlot.RequirementSlotData.requirementType == RequirementType.Normal;

            if (foodBox != null)
                foodBox.transform.SetParent(popSlot.View.Transform);

            int     siblingIndex  = popSlot.View.Transform.GetSiblingIndex();
            Vector3 startPosition = popSlot.View.Transform.position;
            var     nextSlot      = TryGetNextRequirementSlot(popSlot, startPosition);
            bool    rePosition    = popSlot.MechanicData.mechanicType == MechanicType.AdsSlot;
            popSlot.PlayPopAnimation(() =>
            {
                if (isNormalRequirement)
                {
                    _collectedRequirementCount = Mathf.Clamp(_collectedRequirementCount + 1, 0, _totalRequirementCount);
                    OnRequirementProgressChanged?.Invoke(_collectedRequirementCount, _totalRequirementCount);
                }

                if (nextSlot != null && nextSlot is RequirementSlot nextRequirementSlot)
                {
                    nextRequirementSlot.PlayPushAnimation(startPosition, siblingIndex, () =>
                    {
                        if (rePosition)
                        {
                            RepositionSlots(immediate: false);
                        }
                    });
                    popSlot.View.Transform.SetParent(null);
                }
                else
                {
                    RepositionSlots(immediate: false);
                }

                if (CheckWinGame())
                {
                    GameEvent<WinGameSignal>.Emit(GameEventConst.WIN_GAME);
                }
            }, nextSlot is null);
        }

        private ISlot TryGetNextRequirementSlot(RequirementSlot popSlot, Vector3 startPosition)
        {
            int index = _currentSlots.FindIndex(x => x == popSlot);
            if (index == -1)
            {
                return null;
            }

            if (_waitSlots.Count == 0)
            {
                _currentSlots[index] = null;
                return null;
            }

            var slot = _waitSlots.Dequeue();

            _currentSlots[index]         = slot;
            slot.View.Transform.position = startPosition;
            return slot;
        }

        private bool TryReceiveFoodBoxFromWaitQueue(ISlot newSlot)
        {
            if (newSlot == null)
            {
                return false;
            }

            if (!(newSlot is RequirementSlot))
            {
                return false;
            }

            RequirementSlot slot = (RequirementSlot)newSlot;
            if (slot.RequirementSlotData == null) return false;
            if (slot.IsCollected)
            {
                return false;
            }

            var foodBox = _waitQueueManager.MatchBoxOnAnySlot(slot.RequirementSlotData.itemId);
            if (foodBox == null) return false;
            DistributeSlot(newSlot, foodBox);
            return true;
        }

        private bool CheckWinGame() { return _collectedRequirementCount >= _totalRequirementCount; }

        /// <summary>
        /// Manually positions all visible slots in a horizontal layout with smooth tween animation.
        /// This replaces Unity's HorizontalLayoutGroup to prevent frame stuttering.
        /// </summary>
        /// <param name="immediate">If true, positions slots immediately without animation. If false, uses tween animation.</param>
        private void RepositionSlots(bool immediate = false)
        {
            if (_parent == null) return;

            // Kill previous reposition animation if it's still running
            if (_repositionSequence != null && _repositionSequence.IsActive())
            {
                _repositionSequence.Kill();
            }

            // Get all active (visible) slots from _currentSlots
            var visibleSlots = _currentSlots
                .Where(slot => slot != null && slot.View != null && slot.View.Transform != null && slot.View.Transform.gameObject.activeSelf)
                .ToList();

            if (visibleSlots.Count == 0) return;

            // Calculate total width first to center the layout
            float totalWidth = 0f;
            foreach (var slot in visibleSlots)
            {
                var rectTransform = slot.View.Transform as RectTransform;
                if (rectTransform != null)
                {
                    totalWidth += rectTransform.rect.width;
                }
            }

            // Add spacing between slots (count - 1 spaces)
            if (visibleSlots.Count > 1)
            {
                totalWidth += _slotSpacing * (visibleSlots.Count - 1);
            }

            // Start from left to center the whole layout
            float currentX = -totalWidth / 2f;

            if (immediate)
            {
                // Position immediately without animation
                foreach (var slot in visibleSlots)
                {
                    var rectTransform = slot.View.Transform as RectTransform;
                    if (rectTransform != null)
                    {
                        // Reset _main child transform if it exists (used by RequirementSlotView for animations)
                        ResetMainChildTransform(slot.View.Transform);

                        rectTransform.anchorMin = new Vector2(0.5f, 0f);
                        rectTransform.anchorMax = new Vector2(0.5f, 0f);
                        //rectTransform.pivot = new Vector2(0f, 0.5f); // Pivot at left-center for consistent positioning
                        rectTransform.anchoredPosition =  new Vector2(currentX + rectTransform.rect.width / 2f, _yAnchorPosition);
                        currentX                       += rectTransform.rect.width + _slotSpacing;
                    }
                }
            }
            else
            {
                // Animate positioning with DOTween
                _repositionSequence = DOTween.Sequence();

                foreach (var slot in visibleSlots)
                {
                    var rectTransform = slot.View.Transform as RectTransform;
                    if (rectTransform != null)
                    {
                        // Reset _main child transform if it exists (used by RequirementSlotView for animations)
                        ResetMainChildTransform(slot.View.Transform);

                        rectTransform.anchorMin = new Vector2(0.5f, 0f);
                        rectTransform.anchorMax = new Vector2(0.5f, 0f);
                        //rectTransform.pivot = new Vector2(0f, 0.5f); // Pivot at left-center for consistent positioning

                        Vector2 targetPosition = new Vector2(currentX + rectTransform.rect.width / 2f, _yAnchorPosition);
                        _repositionSequence.Join(rectTransform.DOAnchorPos(targetPosition, _tweenDuration).SetEase(Ease.OutQuad));
                        currentX += rectTransform.rect.width + _slotSpacing;
                    }
                }
            }
        }

        /// <summary>
        /// Resets the _main child transform localPosition to zero if it exists.
        /// This prevents offset issues caused by PlayPushAnimation/PlayPopAnimation.
        /// </summary>
        private void ResetMainChildTransform(Transform slotTransform)
        {
            if (slotTransform == null) return;

            // Find _main child (used by RequirementSlotView)
            var mainChild = slotTransform.Find("_main");
            if (mainChild == null)
            {
                // Try alternative common names
                mainChild = slotTransform.Find("Main");
            }

            if (mainChild != null)
            {
                // Kill any ongoing tweens on this transform
                DOTween.Kill(mainChild);

                // Reset to zero position
                mainChild.localPosition = Vector3.zero;

                // Also reset CanvasGroup alpha if exists
                var canvasGroup = mainChild.GetComponent<CanvasGroup>();
                if (canvasGroup != null)
                {
                    canvasGroup.alpha = 1f;
                }
            }
        }
    }
}