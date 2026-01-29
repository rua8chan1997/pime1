
/*
 * Author:     VietHQ
 * Email:      viethq@falcongames.com
 * Company:    Falcon Games
 * Date:       2025-08-22
 * Description: 
 */

using System;
using UnityEngine;

namespace Falcon.Modules.Lives.Runtime
{
    [Serializable]
    public class StaminaNewConfigData
    {
        public int maxStamina;
        public int regenAmount;
        public int regenIntervalSeconds;
        public int staminaPerUse;

        public StaminaNewConfigData()
        {
            this.maxStamina = -1;
            this.regenAmount = -1;
            this.regenIntervalSeconds = -1;
            this.staminaPerUse = -1;
        }

        public StaminaNewConfigData(int maxStamina, int regenAmount, int regenIntervalSeconds, int staminaPerUse)
        {
            this.maxStamina = maxStamina;
            this.regenAmount = regenAmount;
            this.regenIntervalSeconds = regenIntervalSeconds;
            this.staminaPerUse = staminaPerUse;
        }
    }
}
