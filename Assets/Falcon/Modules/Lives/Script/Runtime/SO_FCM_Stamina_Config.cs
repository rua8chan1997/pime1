
/*
 * Author:     VietHQ
 * Email:      viethq@falcongames.com
 * Company:    Falcon Games
 * Date:       2025-06-04
 * Description: 
 */

using UnityEngine;

namespace Falcon.Modules.Lives.Runtime
{
    /// <summary>
    /// Stamina Config
    /// </summary>
    [CreateAssetMenu(fileName = "SO_FCM_StaminaConfig", menuName = "Configs/Stamina Config")]
    public class SO_FCM_Stamina_Config : ScriptableObject
    {
        public string staminaId = "Lives"; // Dùng cho hệ thống nhiều loại stamina
        public int maxStamina = 5;
        public int startStamina = 5;
        public int regenAmount = 1;
        public int regenIntervalSeconds = 300;
        public int staminaPerUse = 1; // Mặc định thôi. Có thể thay đổi mỗi lúc dùng 1 số lượng khác nhau.
        public bool runInBackground = true; // Hồi stamina cả khi không mở game.
    }
}
