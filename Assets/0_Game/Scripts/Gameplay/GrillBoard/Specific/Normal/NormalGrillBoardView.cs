namespace Game.Gameplay.GrillBoard
{
    using UnityEngine;

    public class NormalGrillBoardView : LayeredGrillBoardView
    {
        [SerializeField] private GameObject _waitDishPrefab;
        [SerializeField] private Transform _waitDishParent;

        protected override GameObject WaitDishPrefab => _waitDishPrefab;
        protected override Transform WaitDishParent => _waitDishParent;
    }
}