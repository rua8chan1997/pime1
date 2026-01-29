namespace Game.Gameplay.BoardItem.Specific
{
    using Game.Scripts.Level;
    using UnityEngine;

    public class NormalGrillsMechanic : ABaseGrillContainerMechanic
    {
        public NormalGrillsMechanic(GrillRowColumn data, Transform rootParent, bool isARow = false) : base(data, rootParent, isARow)
        {
        }

        protected override string Path { get; } = "InGame/NormalContainer";
    }
}