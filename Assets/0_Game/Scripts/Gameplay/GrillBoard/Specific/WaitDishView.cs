namespace Game.Gameplay.GrillBoard
{
    using System;
    using System.Collections.Generic;
    using DG.Tweening;
    using Item;
    using UnityEngine;

    public class WaitDishView : MonoBehaviour
    {
        [SerializeField] private List<Transform> _slots;
        [SerializeField] private SpriteRenderer  _spriteRenderer;

        private          int                                  _layer;
        private readonly float                                _defaultScale = 0.4f;
        private readonly Dictionary<int, ABaseItemController> _items        = new Dictionary<int, ABaseItemController>();

        public void Init(int layer)
        {
            _layer                       = layer;
            _spriteRenderer.sortingOrder = -20 + layer;
        }

        public void AddItem(ABaseItemController itemController, int slot)
        {
            if (itemController == null || itemController.ItemViewInstance == null) return;
            _items[slot] = itemController;
            var itemView = itemController.ItemViewInstance;
            itemView.transform.SetParent(_slots[slot]);
            itemView.transform.localPosition = Vector3.zero;
            itemView.transform.localScale    = Vector3.one * _defaultScale;
            itemView.transform.localRotation = Quaternion.Euler(0, 0, -30);
            itemView.gameObject.SetActive(false);
        }

        public void AddItem(ABaseItemController itemController)
        {
            if (itemController == null || itemController.ItemViewInstance == null) return;
            int slot = -1;
            for (int i = 0; i < _slots.Count; i++)
            {
                if (!_items.TryGetValue(i, out var item) || item == null || item.ItemId == -1)
                {
                    slot = i;
                    break;
                }
            }

            if (slot == -1)
            {
                Debug.Log("No slot selected");
                return;
            }

            _items[slot] = itemController;
            var itemView = itemController.ItemViewInstance;
            itemView.transform.SetParent(_slots[slot]);
            itemView.transform.localPosition = Vector3.zero;
            itemView.transform.localScale    = Vector3.one * _defaultScale;
            itemView.transform.localRotation = Quaternion.Euler(0, 0, -30);
            itemView.gameObject.SetActive(false);
        }

        public void ReleaseItem(ABaseItemController itemController)
        {
            int key = -1;
            foreach (var kvp in _items)
            {
                if (kvp.Value == itemController)
                {
                    key = kvp.Key;
                    break;
                }
            }

            _items[key] = null;
        }

        public void UpdateActiveState(bool isTopOfStack)
        {
            foreach (var itemController in _items.Values)
            {
                if (itemController == null || itemController.ItemViewInstance == null) continue;
                var itemView = itemController.ItemViewInstance;
                if (isTopOfStack)
                {
                    itemView.transform.localScale = Vector3.zero;
                    itemView.gameObject.SetActive(true);
                    itemView.transform.DOScale(_defaultScale, 0.2f).SetEase(Ease.OutBack);
                }
                else
                {
                    itemView.gameObject.SetActive(false);
                }
            }
        }

        public Dictionary<int, ABaseItemController> GetItemsBySlot() { return new Dictionary<int, ABaseItemController>(_items); }

        public void OnClear(float duration, float delay, Action onComplete)
        {
            _items.Clear();

            _spriteRenderer.DOFade(0, duration).SetDelay(delay).OnComplete(() =>
            {
                onComplete?.Invoke();
                _spriteRenderer.color = new Color(1, 1, 1, 1);
            });
        }

        public void Reset()
        {
            foreach (var kvp in _items)
            {
                var itemController = kvp.Value;
                if (itemController != null)
                {
                    itemController.Dispose();
                }
            }

            _items.Clear();
            _spriteRenderer.color = new Color(1, 1, 1, 1);
            _spriteRenderer.DOKill();
        }
    }
}