namespace Game.Gameplay.BoardItem.Specific
{
    using Game.Gameplay.Utilities;
    using System.Collections.Generic;
    using System.Linq;
    using Game.Gameplay.GrillBoard;
    using Game.Scripts.Level;
    using UnityEngine;

    public class MoveGrillsView : GrillRowColumnView
    {
        private float _speed = 1f;
        private float _step;
        private Vector3 _direction;
        private float _boundary;
        private List<Transform> _grillTransforms;
        private bool _isInitialized;

        public override void Init(List<GrillData> listGrillData, List<GrillBoardController> listGrills, bool isARow = false)
        {
            base.Init(listGrillData, listGrills, isARow);

            _grillTransforms = listGrills.Select(g => g.View.transform).ToList();

            if (_isARow)
            {
                _direction = Vector3.right;
                _step = listGrillData.Count * BoardConstant.GrillBoardWidth;
                var centerOffset = listGrillData.Count % 2 != 0 ? ((listGrillData.Count - 1) / 2f) * BoardConstant.GrillBoardWidth : (listGrillData.Count / 2f) * BoardConstant.GrillBoardWidth;
                _boundary = centerOffset + BoardConstant.GrillBoardWidth;
            }
            else
            {
                _direction = Vector3.up;
                _step = listGrillData.Count * BoardConstant.GrillBoardHeight;
                var centerOffset = listGrillData.Count % 2 != 0 ? ((listGrillData.Count - 1) / 2f) * BoardConstant.GrillBoardHeight : (listGrillData.Count / 2f) * BoardConstant.GrillBoardHeight;
                _boundary = centerOffset + BoardConstant.GrillBoardHeight;
            }

            _isInitialized = true;
        }

        public void UpdateMovement(float deltaTime)
        {
            if (!_isInitialized) return;

            foreach (var grillTransform in _grillTransforms)
            {
                grillTransform.localPosition += _direction * (_speed * deltaTime);

                if (_isARow)
                {
                    if (grillTransform.localPosition.x > _boundary)
                    {
                        grillTransform.localPosition += new Vector3(-_step, 0, 0);
                    }
                }
                else
                {
                    if (grillTransform.localPosition.y > _boundary)
                    {
                        grillTransform.localPosition += new Vector3(0, -_step, 0);
                    }
                }
            }
        }
    }
}
