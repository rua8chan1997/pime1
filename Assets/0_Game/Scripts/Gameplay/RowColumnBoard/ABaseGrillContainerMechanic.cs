namespace Game.Gameplay.BoardItem
{
    using System.Collections.Generic;
    using GrillBoard;
    using Utilities;
    using Game.Scripts.Level;
    using UnityEngine;

    public abstract class ABaseGrillContainerMechanic
    {
        private readonly   List<GrillBoardController> _listGrills;
        protected readonly GrillRowColumnView         _view;
        private readonly   GrillRowColumn             _data;
        private readonly   bool                       _isARow;

        protected virtual string                     Path       { get; }
        public            List<GrillBoardController> ListGrills => _listGrills;
        public            GrillRowColumnView         View       => _view;

        public ABaseGrillContainerMechanic(GrillRowColumn data, Transform rootParent, bool isARow = false)
        {
            _data       = data;
            _isARow     = isARow;
            _listGrills = new List<GrillBoardController>();
            _view       = GetView();
            _view.transform.SetParent(rootParent);
            _view.transform.localPosition = Vector3.zero;
            SpawnGrills();
        }

        public virtual void Active()
        {
            _view.Active(_data.listGrill, _isARow);
            foreach (var grill in _listGrills)
            {
                grill.Active();
            }
        }

        public virtual bool CheckAvailableGrillBoard()
        {
            foreach (var grill in _listGrills)
            {
                if (grill.Type == MechanicType.Conveyor)
                {
                }
                else if (grill.HasAvailableSlot)
                    return true;
            }

            return false;
        }

        public virtual void Update(float deltaTime) { }

        public virtual void Reset()
        {
            foreach (var grill in _listGrills)
            {
                grill.Reset();
            }

            _listGrills.Clear();
            if (_view && _view.gameObject)
            {
                _view.transform.SetParent(null);

                try
                {
                    GameManagerLucNN.ins.Return(_view.gameObject);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"Failed to return grill container view to pool: {_view.gameObject.name}. Error: {e.Message}");
                }
            }
        }

        private void SpawnGrills()
        {
            foreach (var grillData in _data.listGrill)
            {
                if (grillData.grillId == -1 || grillData.mechanicData == null) continue;

                var position = CalculateGrillPosition(grillData, _isARow);
                var grill    = new GrillBoardController(grillData, _view.transform, _isARow, position);
                grill.onItemCollected += Collecting.CollectionManager.Instance.CollectItem;
                _listGrills.Add(grill);
            }

            _view.Init(_data.listGrill, _listGrills, _isARow);
        }

        protected virtual Vector3 CalculateGrillPosition(GrillData grillData, bool isOnRow)
        {
            return isOnRow
                ? new Vector3(grillData.position.x * BoardConstant.GrillBoardWidth, 0, 0)
                : new Vector3(0, grillData.position.y * BoardConstant.GrillBoardHeight, 0);
        }

        private GrillRowColumnView GetView()
        {
            var prefab = AssetLoadingManager.GetPrefab(Path);
            return GameManagerLucNN.ins.Rent(prefab).GetComponent<GrillRowColumnView>();
        }
    }
}