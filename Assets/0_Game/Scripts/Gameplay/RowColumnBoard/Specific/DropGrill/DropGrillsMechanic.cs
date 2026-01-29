namespace Game.Gameplay.BoardItem.Specific
{
    using System;
    using System.Collections.Generic;
    using DG.Tweening;
    using Game.Gameplay.Camera;
    using Game.Gameplay.GrillBoard;
    using Game.Gameplay.Utilities;
    using Game.Scripts.Level;
    using UnityEngine;

    public class DropGrillsMechanic : ABaseGrillContainerMechanic
    {
        private readonly Dictionary<GrillBoardController, Action<bool>> _boardHandlers = new Dictionary<GrillBoardController, Action<bool>>();

        private int _totalGrillBoardInView;

        protected override string Path => "RowColumn/DropGrillsView";

        public DropGrillsMechanic(GrillRowColumn data, Transform rootParent, bool isARow = false) : base(data, rootParent, isARow)
        {
            var aspect = 0.65f;
            if (CameraController.Instance.MainCamera != null)
                _totalGrillBoardInView = isARow ? 3 : Mathf.FloorToInt(CameraController.Instance.MainCamera.orthographicSize * 2 * aspect / 2.4f);
            
            Debug.Log("Total Viewd Grill board " + _totalGrillBoardInView);

            foreach (var boardController in ListGrills)
            {
                RegisterBoardHandler(boardController);
            }
        }

        public override void Reset()
        {
            CleanupBoardHandlers();
            base.Reset();
        }

        private void OnBoardIsEmpty(GrillBoardController board, bool isByCollected)
        {
            DOVirtual.DelayedCall((isByCollected ? 0.5f : 0), () =>
            {
                if (View is DropGrillsView dropView)
                {
                    dropView.PopGrillBoard(board);
                }

                ListGrills.Remove(board);
                if (_boardHandlers.TryGetValue(board, out var handler))
                {
                    board.onGrillBoardEmpty -= handler;
                    _boardHandlers.Remove(board);
                }
            });
        }

        private void RegisterBoardHandler(GrillBoardController board)
        {
            void EmptyHandler(bool isByCollected) => OnBoardIsEmpty(board, isByCollected);
            board.onGrillBoardEmpty += EmptyHandler;
            _boardHandlers[board]   =  EmptyHandler;
        }

        private void CleanupBoardHandlers()
        {
            foreach (var kvp in _boardHandlers)
            {
                kvp.Key.onGrillBoardEmpty -= kvp.Value;
            }

            _boardHandlers.Clear();
        }

        protected override Vector3 CalculateGrillPosition(GrillData grillData, bool isOnRow)
        {
            return isOnRow
                ? new Vector3(grillData.position.x * BoardConstant.GrillBoardWidth, 0, 0)
                : new Vector3(0, grillData.position.y * 2.4f, 0);
        }

        public override bool CheckAvailableGrillBoard()
        {
            if (ListGrills.Count <= _totalGrillBoardInView)
                return base.CheckAvailableGrillBoard();
            else
            {
                for (int i = 0; i < _totalGrillBoardInView; i++)
                {
                    var grill = ListGrills[i];
                    if (grill.Type == MechanicType.Conveyor)
                    {
                    }
                    else if (grill.HasAvailableSlot)
                        return true;
                }

                return false;
            }
        }
    }
}