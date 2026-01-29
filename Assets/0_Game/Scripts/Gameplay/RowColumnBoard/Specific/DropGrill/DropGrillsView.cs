namespace Game.Gameplay.BoardItem.Specific
{
    using System.Collections.Generic;
    using System.Linq;
    using DG.Tweening;
    using Game.Gameplay.GrillBoard;
    using Game.Gameplay.Utilities;
    using Game.Scripts.Level;
    using UnityEngine;

    public class DropGrillsView : GrillRowColumnView
    {
        private float           _dropSpeed     = 0.5f;
        private List<Transform> _listTransform = new List<Transform>();

        public override void Init(List<GrillData> grillDatas, List<GrillBoardController> grills, bool isARow = false)
        {
            base.Init(grillDatas, grills, isARow);
            
            _listTransform = grills.Select(x =>  x.View.transform).ToList();
        }

        public void PopGrillBoard(GrillBoardController grillBoard)
        {
            var grillTransform = grillBoard.View.transform;
            if (!_listTransform.Contains(grillTransform)) return;

            _listTransform.Remove(grillTransform);
            
            var sequence = DOTween.Sequence();
            Vector3 targetPos = _isARow 
                ? grillTransform.position + Vector3.up * 10f
                : grillTransform.position + Vector3.left * 10f;

            sequence.Append(grillTransform.DOMove(targetPos, _dropSpeed).SetEase(Ease.OutBack));
            sequence.OnComplete(() =>
            {
                if (!grillTransform || !grillTransform.gameObject) return;
                grillTransform.SetParent(null);
                try
                {
                    GameManagerLucNN.ins.Return(grillTransform.gameObject);
                }
                catch (System.Exception e)
                {
                    UnityEngine.Debug.LogWarning($"Failed to return drop grill to pool: {grillTransform.gameObject.name}. Error: {e.Message}");
                }
            });
            
            for (int i = 0; i < _listTransform.Count; i++)
            {
                float spacing = _isARow ? BoardConstant.GrillBoardWidth : 2.4f; // Adjust this value based on your grill board size
                Vector3 newPos = _isARow 
                    ? new Vector3(i * spacing , 0, 0) 
                    : new Vector3(0, i * spacing , 0);
                _listTransform[i].DOLocalMove(newPos, _dropSpeed).SetDelay(_dropSpeed * 0.5f);
            }
        }
    }
}