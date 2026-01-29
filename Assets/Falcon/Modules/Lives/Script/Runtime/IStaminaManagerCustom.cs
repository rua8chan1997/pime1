
/*
 * Author:     VietHQ
 * Email:      viethq@falcongames.com
 * Company:    Falcon Games
 * Date:       2025-06-09
 * Description: 
 */

using System;
using UnityEngine;

namespace Falcon.Modules.Lives.Runtime
{
    public interface IStaminaManagerCustom
    {
        //public void LoadAllData();
        public string StaminaIdDefault();
        public void SaveData(string staminaId, StaminaData staminaData);
        public void SaveNewConfig(string staminaId, StaminaNewConfigData newStaminaConfigData);
        public DateTime GetDateTimeNow();
    }
}
