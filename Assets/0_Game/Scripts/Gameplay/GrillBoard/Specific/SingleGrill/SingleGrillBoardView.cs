namespace Game.Gameplay.GrillBoard
{
    using Game.Gameplay.Item;
    using UnityEngine;

    public class SingleGrillBoardView : LayeredGrillBoardView
    {
        [SerializeField] private GameObject _waitDishPrefab;
        [SerializeField] private Transform _waitDishParent;

        protected override GameObject WaitDishPrefab => _waitDishPrefab;
        protected override Transform WaitDishParent => _waitDishParent;
    }
}