using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Level;

namespace MapTool.Core
{
    public enum MechanicContext
    {
        RowColumn,
        Grill,
        Item,
        Slot
    }

    public static class MechanicHelper
    {
        public static List<MechanicType> GetValidMechanics(MechanicContext context)
        {
            switch (context)
            {
                case MechanicContext.RowColumn:
                    return new List<MechanicType>
                    {
                        MechanicType.Normal,
                        MechanicType.DropGrill,
                        MechanicType.MoveGrill,
                    };
                    
                case MechanicContext.Grill:
                    return new List<MechanicType>
                    {
                        MechanicType.Normal,
                        MechanicType.AdsGrill,
                        MechanicType.AutoGrill,
                        MechanicType.Conveyor,
                        MechanicType.CountdownGrill,
                        MechanicType.SingleGrill,
                        MechanicType.UnlockGrill,
                        MechanicType.WoodenTray,
                    };
                    
                case MechanicContext.Item:
                    return new List<MechanicType>
                    {
                        MechanicType.Normal,
                        MechanicType.Frozen,
                        MechanicType.HiddenItem,
                        MechanicType.Pestle,
                    };

                case MechanicContext.Slot:
                    return new List<MechanicType>
                    {
                        MechanicType.Normal
                    };

                default:
                    return new List<MechanicType>();
            }
        }

        public static List<string> GetValidMechanicNames(MechanicContext context)
        {
            return GetValidMechanics(context).Select(m => m.ToString()).ToList();
        }
    }
}
