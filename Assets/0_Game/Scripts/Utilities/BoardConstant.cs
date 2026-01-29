using UnityEngine;

namespace Game.Gameplay.Utilities
{
    public class BoardConstant
    {
        public static int   MaxLayerCount                = 4;
        public static int   MaxWaitDishForDefaultSpacing = 7;
        public const  float GrillBoardWidth              = 2.9f;
        public const  float WaitDishOffSet               = 0.07f;

        public static float GrillBoardHeight => 3f;

        public const float MapOffsetY = -0.7f;

        private const float Distance = 0.1f;
    }
}