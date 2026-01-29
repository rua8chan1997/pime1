namespace Game.Gameplay.GrillBoard.Mechanic
{
    using System.Collections.Generic;
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Gameplay.Item;
    using Game.Scripts.Level;
    using UnityEngine;

    public abstract class AConditionalGrillMechanic<TView> : NormalGrillMechanic
        where TView : ABaseGrillBoardView, ILayeredGrillView
    {
        protected        TView _view;
        private readonly int   _requiredMatches;
        protected        int   _remainingMatches;
        private          bool  _isInitializing;

        protected AConditionalGrillMechanic(GrillData data, int requiredMatches) : base(data)
        {
            _requiredMatches  = requiredMatches;
            _remainingMatches = requiredMatches;
        }

        protected abstract string ViewResourcePath { get; }

        protected abstract void OnViewInitialize(TView view);

        protected abstract bool ShouldProcessMatch(ItemMatchedSignal signal);

        public override void Reset()
        {
            base.Reset();
            _remainingMatches = _requiredMatches;
            _isInitializing   = false;
            GameEvent<ItemMatchedSignal>.Unregister(GameEventConst.ITEM_MATCHED, OnItemMatched, null);
            _view = null;
        }

        public sealed override ABaseGrillBoardView CreateView(Transform rootTransform, bool isOnRow)
        {
            var prefab = Resources.Load<TView>(ViewResourcePath);

            if (prefab == null)
            {
                return null;
            }

            _view                         = GameManagerLucNN.ins.Rent(prefab.gameObject, rootTransform).GetComponent<TView>();
            _view.transform.localPosition = Vector3.zero;

            OnViewInitialize(_view);

            SetLayeredView(_view);
            return _view;
        }

        public sealed override void InitializeItems(List<ItemData> itemDataList, GrillBoardController controller)
        {
            _isInitializing = true;
            try
            {
                base.InitializeItems(itemDataList, controller);

                foreach (var item in Items)
                {
                    item?.ItemViewInstance?.gameObject.SetActive(false);
                }

                GameEvent<ItemMatchedSignal>.Unregister(GameEventConst.ITEM_MATCHED, OnItemMatched, null);
                GameEvent<ItemMatchedSignal>.Register(GameEventConst.ITEM_MATCHED, OnItemMatched, null);
            }
            finally
            {
                _isInitializing = false;
            }
        }

        private void OnItemMatched(ItemMatchedSignal signal)
        {
            if (!ShouldProcessMatch(signal)) return;
            if (_remainingMatches <= 0) return;
            if (_view == null) return;

            _remainingMatches--;
            OnMatchProcessed(_remainingMatches);

            if (_remainingMatches <= 0)
            {
                OnUnlockComplete();
            }
        }

        protected virtual void OnMatchProcessed(int remainingMatches) { }

        protected virtual void OnUnlockComplete()
        {
            if (_view.Container is GrillBoardController grillController)
            {
                foreach (var item in grillController.Items)
                {
                    item?.ItemViewInstance?.gameObject.SetActive(true);
                }
            }

            GameEvent<ItemMatchedSignal>.Unregister(GameEventConst.ITEM_MATCHED, OnItemMatched, null);
        }

        public override bool CanReceiveItem(ABaseItemController item, GrillBoardController controller)
        {
            if (_isInitializing) return true;
            return _remainingMatches <= 0 && base.CanReceiveItem(item, controller);
        }

        protected virtual bool CanReleaseWhenInitializing => false;

        public override bool CanReleaseItem(ABaseItemController item, GrillBoardController controller)
        {
            if (_isInitializing && !CanReleaseWhenInitializing) return false;
            return _remainingMatches <= 0 && base.CanReleaseItem(item, controller);
        }

        public override bool CheckCanCollectItem(GrillBoardController controller) { return _remainingMatches <= 0 && base.CheckCanCollectItem(controller); }
    }
}