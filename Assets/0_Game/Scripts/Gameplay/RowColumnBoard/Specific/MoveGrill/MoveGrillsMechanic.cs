namespace Game.Gameplay.BoardItem.Specific
{
    using Game.Scripts.Level;
    using UnityEngine;

    public class MoveGrillsMechanic : ABaseGrillContainerMechanic
    {
        protected override string Path => "RowColumn/MoveGrillsView";

        public MoveGrillsMechanic(GrillRowColumn data, Transform rootParent, bool isARow = false) : base(data, rootParent, isARow)
        {
        }

        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);
            if (_view is MoveGrillsView moveView)
            {
                moveView.UpdateMovement(deltaTime);
            }
        }
    }
}
