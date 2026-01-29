namespace Game.Gameplay.Utilities
{
    using UnityEngine;

    public static class ColorUtilities
    {
        public static Color GetColor(int id)
        {
            switch (id)
            {
                case 1:
                    return Color.blue;
                case 2:
                    return Color.green;
                case 3:
                    return Color.red;
                case 4:
                    return Color.yellow;
                case 5:
                    return Color.cyan;
                case 6:
                    return Color.gray;
                case 7:
                    return Color.magenta;
                default:
                    return Color.white;
            }
        }
    }
}