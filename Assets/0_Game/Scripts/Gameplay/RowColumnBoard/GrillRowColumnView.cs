namespace Game.Gameplay.BoardItem
{
    using System.Collections.Generic;
    using Game.Gameplay.GrillBoard;
    using Game.Scripts.Level;
    using UnityEngine;

    public class GrillRowColumnView : MonoBehaviour
    {
        private   int  _id;
        protected bool _isARow;

        public virtual void Init(List<GrillData> grillDatas, List<GrillBoardController> grills, bool isARow = false)
        {
            _isARow = isARow;
        }
        
        public virtual void Active(List<GrillData> grillDatas, bool isARow = false)
        {
            
        }
    }
}