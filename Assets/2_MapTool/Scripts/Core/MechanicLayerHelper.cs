using System.Linq;
using Game.Scripts.Level;
using UnityEngine;

namespace MapTool.Core
{
    public static class MechanicLayerHelper
    {
        public static int GetMaxItemsPerLayer(MechanicType mechanic)
        {
            switch (mechanic)
            {
                case MechanicType.SingleGrill:
                    return 1;
                case MechanicType.Conveyor:
                    return 999;
                case MechanicType.Normal:
                case MechanicType.AutoGrill:
                case MechanicType.CountdownGrill:
                case MechanicType.UnlockGrill:
                case MechanicType.MoveGrill:
                case MechanicType.AdsGrill:
                case MechanicType.WoodenTray:
                default:
                    return 3;
            }
        }

        public static int CalculateLayerCount(GrillData grillData)
        {
            if (grillData == null || grillData.listItems == null) return 0;

            int validItems = grillData.listItems.Count(item => item != null && item.itemId >= 0);
            int perLayer = Mathf.Max(1, GetMaxItemsPerLayer(grillData.mechanicData?.mechanicType ?? MechanicType.Normal));
            if (validItems == 0) return 0;
            return Mathf.CeilToInt(validItems / (float)perLayer);
        }

        public static int CalculateAllLayerCount(GrillData grillData){
            if (grillData == null || grillData.listItems == null) return 0;
            int validItems = grillData.listItems.Count(item => item != null);
            int perLayer = Mathf.Max(1, GetMaxItemsPerLayer(grillData.mechanicData?.mechanicType ?? MechanicType.Normal));
            if (validItems == 0) return 0;
            return Mathf.CeilToInt(validItems / (float)perLayer);
        }
    }
}

