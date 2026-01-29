namespace Game.Manager
{
    using System.Collections.Generic;
    using System.Linq;
    using Falcon.Helpers.EventBus;
    using Events;
    using Gameplay.BoardItem;
    using Gameplay.Camera;
    using Gameplay.Collecting;
    using Gameplay.GrillBoard;
    using Gameplay.Item;
    using Gameplay.RequirementQueue;
    using Game.Gameplay.Utilities;
    using Gameplay.WaitingQueue;
    using ItemStorage;
    using Scripts.Level;
    using MapTool.Core;
    using UnityEngine;

    public class LogicBoardManager
    {
        public static LogicBoardManager Instance { get; private set; }

        private readonly List<GrillsContainer>     _listContainers;
        private readonly HashSet<ABaseItemController> _activeItems;
        private readonly Transform                 _requirementSlotsParent;
        private readonly Transform                 _waitingSlotsParent;
        private readonly Transform                 _rootParent;

        private RequirementSlotsManager _requirementSlotsManager;
        private WaitingSlotsManager     _waitingSlotsManager;

        private bool _isActive;
        private int  _cachedTotalRequirements;

        public IQueueManager             RequirementQueueManager  => _requirementSlotsManager;
        public RequirementSlotsManager   RequirementSlotsInstance => _requirementSlotsManager;
        public IQueueManager             WaitingQueueManager      => _waitingSlotsManager;
        public List<GrillsContainer>     GrillsContainers         => _listContainers;
        public HashSet<ABaseItemController> ActiveItems              => _activeItems;


        public LogicBoardManager(Transform rootParent, Transform requirementSlotsParent, Transform waitingSlotsParent)
        {
            Instance                = this;
            _rootParent             = rootParent;
            _listContainers         = new  List<GrillsContainer>();
            _activeItems            = new  HashSet<ABaseItemController>();
            _requirementSlotsParent = requirementSlotsParent;
            _waitingSlotsParent     = waitingSlotsParent;
        }

        public void CreateMap(LevelData levelData)
        {
            var getDynamicStrategy = ItemStorageFactory.CreateItemGetDynamic(0);
            var storageStrategy    = ItemStorageFactory.CreateStrategy(0);
            ItemStorageService.Instance.InitializeWithStrategy(storageStrategy, getDynamicStrategy);

            _waitingSlotsManager     = new WaitingSlotsManager(levelData.waitingList, _requirementSlotsManager, _waitingSlotsParent);
            _requirementSlotsManager = new RequirementSlotsManager(levelData.requirementList, _requirementSlotsParent, _waitingSlotsManager);

            bool isCreateByRow = levelData.grillRows != null && levelData.grillRows.Count > 0;
            var  listGrillData = isCreateByRow ? levelData.grillRows : levelData.grillColumns;

            foreach (var data in listGrillData)
            {
                foreach (var grill in data.listGrill)
                {
                    int maxLayerCount = MechanicLayerHelper.CalculateAllLayerCount(grill);
                    BoardConstant.MaxLayerCount = Mathf.Max(BoardConstant.MaxLayerCount, maxLayerCount);
                }
            }

            CameraController.Instance.SetCameraSize(Mathf.Min(levelData.GetMaxColumn(), 3) * BoardConstant.GrillBoardWidth, Mathf.Min(levelData.GetMaxRow(), 4) * BoardConstant.GrillBoardHeight, InGameManager.Instance.GameplayRect);
            int count = 0;
            foreach (var data in listGrillData)
            {
                var grillContainer = new GrillsContainer(data, _rootParent, isCreateByRow, count++, listGrillData.Count);
                _listContainers.Add(grillContainer);
            }

            _cachedTotalRequirements = levelData.requirementList.listSlots.Count;
        }

        public void ActiveMap()
        {
            foreach (var container in _listContainers)
            {
                container.Active();
            }

            _isActive = true;

            GameEvent<FocusGrillOnTutorialSignal>.Register(GameEventConst.FOCUS_GRILL_ON_TUTORIAL, OnFocusTutorial, null);
            GameEvent<UnFocusGrillOnTutorialSignal>.Register(GameEventConst.UNFOCUS_GRILL_ON_TUTORIAL, OnUnfocusTutorial, null);
        }

        public void ResetMap()
        {
            ItemStorageService.Instance.Reset();

            WaitingQueueManager?.Reset();
            RequirementQueueManager?.Reset();
            CollectionManager.Instance.Reset();
            GrillBoardRegistry.Instance.Clear();
            _waitingSlotsManager     = null;
            _requirementSlotsManager = null;
            foreach (var container in _listContainers)
            {
                container.Reset();
            }

            _listContainers.Clear();
            _activeItems.Clear();

            GameEvent<FocusGrillOnTutorialSignal>.Unregister(GameEventConst.FOCUS_GRILL_ON_TUTORIAL, OnFocusTutorial, null);
            GameEvent<UnFocusGrillOnTutorialSignal>.Unregister(GameEventConst.UNFOCUS_GRILL_ON_TUTORIAL, OnUnfocusTutorial, null);
        }

        public void Update(float deltaTime)
        {
            if (!_isActive) return;
            foreach (var container in _listContainers)
            {
                container.Update(deltaTime);
            }

            foreach (var item in _activeItems)
            {
                item.Update(deltaTime);
            }
        }


        public void RegisterItem(ABaseItemController item)
        {
            if (!_activeItems.Contains(item))
            {
                _activeItems.Add(item);
            }
        }

        public void UnregisterItem(ABaseItemController item)
        {
            if (_activeItems.Contains(item))
            {
                _activeItems.Remove(item);
            }
        }

        public bool CheckItemActive(ABaseItemController item)
        {
            if (_activeItems.Contains(item))
            {
                return true;
            }

            return false;
        }

        public void TrackCollectMatch3()
        {
            _cachedTotalRequirements -= 1;
            if (_cachedTotalRequirements <= 0)
            {
                InGameManager.Instance.LevelState = 1;
            }
        }

        #region Tutorial

        private ABaseGrillBoardView _toGrill;
        private ABaseGrillBoardView _fromGrill;

        private void OnFocusTutorial(FocusGrillOnTutorialSignal signal)
        {
            var listGrill = _listContainers.SelectMany(x => x.ListGrill).ToList();
            _toGrill   = listGrill[signal.toGrillIndex].View;
            _fromGrill = listGrill[signal.fromGrillIndex].View;
            _toGrill.FocusToThisBoard();
            _fromGrill.FocusToSlot(signal.fromSlotIndex);
        }

        private void OnUnfocusTutorial(UnFocusGrillOnTutorialSignal signal)
        {
            _toGrill?.UnFocusAll();
            _fromGrill?.UnFocusAll();
        }

        private ABaseGrillBoardView GetGrillView(int grillIndex)
        {
            var listGrill = _listContainers.SelectMany(x => x.ListGrill).ToList();
            if (grillIndex < 0 || grillIndex >= listGrill.Count) return null;
            return listGrill[grillIndex].View;
        }

        public Vector3 GetSlotPosition(int grillIndex, int slotIndex)
        {
            var grillView = GetGrillView(grillIndex);
            if (grillView == null || slotIndex < 0 || slotIndex >= grillView.Slots.Length)
                return Vector3.zero;
            return grillView.Slots[slotIndex].position;
        }

        private GrillBoardController GetGrillController(int grillIndex)
        {
            var listGrill = _listContainers.SelectMany(x => x.ListGrill).ToList();
            if (grillIndex < 0 || grillIndex >= listGrill.Count) return null;
            return listGrill[grillIndex];
        }

        public ABaseItemController GetItemAtSlot(int grillIndex, int slotIndex)
        {
            var grillController = GetGrillController(grillIndex);
            if (grillController == null || slotIndex < 0 || slotIndex >= grillController.Items.Count)
                return null;
            return grillController.Items[slotIndex];
        }

        #endregion

        public List<ItemLocation> GetAllBoardItems()
        {
            var locations = new List<ItemLocation>();

            foreach (var container in _listContainers)
            {
                foreach (var grillBoard in container.ListGrill)
                {
                    string grillBoardId = grillBoard.GrillBoardId;

                    for (int slot = 0; slot < grillBoard.Items.Count; slot++)
                    {
                        var item = grillBoard.Items[slot];
                        if (item != null && item.ItemViewInstance != null)
                        {
                            locations.Add(new ItemLocation
                            {
                                GrillBoardId = grillBoardId,
                                Layer        = 0,
                                Slot         = slot,
                                ItemData     = new ItemData { itemId = item.ItemId },
                                Controller   = item
                            });
                        }
                    }
                }
            }

            return locations;
        }

        public GrillBoardController FindGrillBoard(string grillBoardId)
        {
            foreach (var container in _listContainers)
            {
                foreach (var grillBoard in container.ListGrill)
                {
                    if (grillBoard.GrillBoardId == grillBoardId)
                    {
                        return grillBoard;
                    }
                }
            }

            return null;
        }
    }
}