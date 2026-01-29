namespace Game.Gameplay.GrillBoard
{
    using Game.Gameplay.Item;
    using UnityEngine;

    public class WoodenTrayView : LayeredGrillBoardView
    {
        [SerializeField] private GameObject _waitDishPrefab;
        [SerializeField] private Transform _waitDishParent;
        private const float LAYER_Y_OFFSET = 0.05f;

        protected override GameObject WaitDishPrefab => _waitDishPrefab;
        protected override Transform WaitDishParent => _waitDishParent;
        protected override float LayerYOffset => LAYER_Y_OFFSET;
    }
}