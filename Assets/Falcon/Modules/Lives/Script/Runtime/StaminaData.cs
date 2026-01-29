
/*
 * Author:     VietHQ
 * Email:      viethq@falcongames.com
 * Company:    Falcon Games
 * Date:       2025-06-04
 * Description: 
 */

using Newtonsoft.Json;
using System;

namespace Falcon.Modules.Lives.Runtime
{
    /// <summary>
    /// StaminaData base. Có thể kế thừa cho từng loại stamina riêng.
    /// </summary>
    [Serializable]
    public class StaminaData
    {
        public int currentStamina;
        public long lastDecreaseFromMaxTime = -1;
        public long unlimitedEndTime;

        [JsonIgnore]
        public bool HasLastDecreaseFromMaxTimeData => (lastDecreaseFromMaxTime != -1);

        [JsonIgnore]
        public DateTime LastDecreaseFromMaxTime
        {
            get
            {
                if (lastDecreaseFromMaxTime >= 0)
                    return new DateTime(lastDecreaseFromMaxTime);
                else
                    return DateTime.MinValue;
            }
            set
            {
                if (value == DateTime.MinValue)
                    lastDecreaseFromMaxTime = -1;
                else
                    lastDecreaseFromMaxTime = value.Ticks;
            }
        }

        [JsonIgnore]
        public DateTime UnlimitedEndTime { get => new DateTime(unlimitedEndTime); set => unlimitedEndTime = value.Ticks; }

        public StaminaData()
        {
            currentStamina = 5;
            LastDecreaseFromMaxTime = DateTime.MinValue;
            UnlimitedEndTime = DateTime.MinValue;
        }

        public StaminaData(int currentStamina)
        {
            this.currentStamina = currentStamina;
            this.LastDecreaseFromMaxTime = DateTime.MinValue;
            this.UnlimitedEndTime = DateTime.MinValue;
        }
    }
}
