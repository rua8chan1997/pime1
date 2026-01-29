namespace Game.Gameplay.Utilities
{
    public class TimeHelper
    {
        public static string FormatTime(float totalSeconds)
        {
            if (totalSeconds < 0) totalSeconds = 0;

            var totalMinutes = (int)totalSeconds / 60;
            var totalHours = totalMinutes / 60;
            var totalDays = totalHours / 24;

            if (totalDays >= 1)
            {
                var remainingHours = totalHours % 24;
                return $"{totalDays}d:{remainingHours:D2}h";
            }

            if (totalHours >= 1)
            {
                var remainingMinutes = totalMinutes % 60;
                return $"{totalHours:D2}h:{remainingMinutes:D2}m";
            }
            
            var remainingSeconds = (int)totalSeconds % 60;
            return $"{totalMinutes:D2}:{remainingSeconds:D2}";
        }
    }
}