using Game.Gameplay.Utilities;

namespace Game.Gameplay.GrillBoard
{
    using System.Collections.Generic;
    using Item;
    using UnityEngine;

    public abstract class LayeredGrillBoardView : ABaseGrillBoardView, ILayeredGrillView
    {
        private readonly List<WaitDishView> _waitDishStack = new List<WaitDishView>();

        protected virtual float LayerYOffset => BoardConstant.WaitDishOffSet;

        protected abstract GameObject WaitDishPrefab { get; }
        protected abstract Transform WaitDishParent { get; }

        public int WaitDishCount => _waitDishStack.Count;

        public void InitializeWaitDishes(int count)
        {
            if (count <= 0) return;
            if (WaitDishPrefab == null || WaitDishParent == null) return;

            float actualLayerYOffset = count > BoardConstant.MaxWaitDishForDefaultSpacing 
                ? (LayerYOffset / count * BoardConstant.MaxWaitDishForDefaultSpacing)
                : LayerYOffset;

            for (int i = 0; i < count; i++)
            {
                var waitDishView = GameManagerLucNN.ins.Rent(WaitDishPrefab, WaitDishParent)
                    .GetComponent<WaitDishView>();
                int visualLayer = count - i;
                waitDishView.transform.localPosition = new Vector3(0, visualLayer * actualLayerYOffset, 0);
                waitDishView.Init(visualLayer);
                _waitDishStack.Add(waitDishView);
            }
        }

        public void AddItemToWaitDish(int waitDishIndex, int slot, ABaseItemController itemController)
        {
            if (waitDishIndex < 0 || waitDishIndex >= _waitDishStack.Count) return;
            if (itemController == null) return;

            _waitDishStack[waitDishIndex].AddItem(itemController, slot);
        }

        public void AddItemToWaitDish(int waitDishIndex, ABaseItemController itemController)
        {
            if (waitDishIndex < 0 || waitDishIndex >= _waitDishStack.Count) return;
            if (itemController == null) return;
            _waitDishStack[waitDishIndex].AddItem(itemController);
        }

        public Dictionary<int, ABaseItemController> GetTopWaitDishItemsBySlot()
        {
            if (_waitDishStack.Count == 0) return new Dictionary<int, ABaseItemController>();
            var tmp = _waitDishStack[0].GetItemsBySlot();

            return tmp;
        }

        public Dictionary<int, ABaseItemController> GetWaitDishItemsBySlot(int waitDishIndex)
        {
            if (waitDishIndex < 0 || waitDishIndex >= _waitDishStack.Count)
                return new Dictionary<int, ABaseItemController>();
            return _waitDishStack[waitDishIndex].GetItemsBySlot();
        }

        public void ReleaseItemInLayer(ABaseItemController item, int waitDishIndex)
        {
            int arrayIndex = waitDishIndex - 1;
            if (arrayIndex < 0 || arrayIndex >= _waitDishStack.Count) return;
            _waitDishStack[arrayIndex].ReleaseItem(item);
        }

        public void RemoveTopWaitDish()
        {
            if (_waitDishStack.Count == 0) return;

            var topWaitDish = _waitDishStack[0];
            _waitDishStack.RemoveAt(0);

            topWaitDish.OnClear(0.3f, 0.5f, () =>
            {
                if (topWaitDish && topWaitDish.gameObject)
                {
                    topWaitDish.transform.SetParent(null);
                    try
                    {
                        GameManagerLucNN.ins.Return(topWaitDish.gameObject);
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogWarning(
                            $"Failed to return wait dish view to pool: {topWaitDish.gameObject.name}. Error: {e.Message}");
                    }
                }

                UpdateActiveStates();
            });
        }

        public override void Reset()
        {
            base.Reset();

            foreach (var waitDishView in _waitDishStack)
            {
                if (waitDishView == null) continue;
                waitDishView.Reset();
                waitDishView.transform.SetParent(null);

                try
                {
                    GameManagerLucNN.ins.Return(waitDishView.gameObject);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning(
                        $"Failed to return wait dish view to pool: {waitDishView.gameObject.name}. Error: {e.Message}");
                }
            }

            _waitDishStack.Clear();
        }

        public void UpdateActiveStates()
        {
            for (int i = 0; i < _waitDishStack.Count; i++)
            {
                _waitDishStack[i].UpdateActiveState(i == 0);
            }
        }

        public void RemoveBottomWaitDishes(int count)
        {
            if (count <= 0) return;

            int actualRemoveCount = Mathf.Min(count, _waitDishStack.Count);

            for (int i = 0; i < actualRemoveCount; i++)
            {
                int lastIndex = _waitDishStack.Count - 1;
                if (lastIndex < 0) break;

                var bottomWaitDish = _waitDishStack[lastIndex];
                _waitDishStack.RemoveAt(lastIndex);

                if (bottomWaitDish != null)
                {
                    bottomWaitDish.Reset();
                    bottomWaitDish.transform.SetParent(null);

                    try
                    {
                        GameManagerLucNN.ins.Return(bottomWaitDish.gameObject);
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogWarning(
                            $"Failed to return bottom wait dish to pool: {bottomWaitDish.gameObject.name}. Error: {e.Message}");
                    }
                }
            }
        }
    }
}