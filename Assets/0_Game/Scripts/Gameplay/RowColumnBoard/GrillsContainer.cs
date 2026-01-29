namespace Game.Gameplay.BoardItem
{
    using System.Collections.Generic;
    using Game.Gameplay.GrillBoard;
    using Game.Gameplay.Utilities;
    using Game.Scripts.Level;
    using UnityEngine;

    public class GrillsContainer
    {
        private readonly ABaseGrillContainerMechanic _mechanic;

        public List<GrillBoardController> ListGrill => _mechanic.ListGrills;

        public GrillsContainer(GrillRowColumn data, Transform rootParent, bool isARow = false, int order = 0, int maxRowColumn = 4)
        {
            _mechanic = GameplayFactory.CreateGrillsContainerMechanic(data, rootParent, isARow);
            var pos = Vector3.zero;
            int maxDistance = isARow ? data.listGrill[^1].position.x - 0 : data.listGrill[^1].position.y - 0;
            maxDistance ++;
            if (isARow)
            {
                pos.x = -(Mathf.Min(maxDistance, 3) - 1) / 2f * BoardConstant.GrillBoardWidth;
                pos.y = (order - (maxRowColumn - 1) / 2f) * BoardConstant.GrillBoardHeight + BoardConstant.MapOffsetY;
            }
            else
            {
                pos.x = (order - (maxRowColumn - 1) / 2f) * BoardConstant.GrillBoardWidth;
                pos.y = -(Mathf.Min(maxDistance, 4) - 1) / 2f * BoardConstant.GrillBoardHeight + BoardConstant.MapOffsetY;
            }

            _mechanic.View.transform.localPosition = pos;
        }

        public void Active() { _mechanic.Active(); }

        public void Update(float deltaTime) { _mechanic.Update(deltaTime); }

        public bool CheckAvailableGrills() { return _mechanic.CheckAvailableGrillBoard(); }

        public void Reset()
        {
            _mechanic.Reset();
        }
    }
}