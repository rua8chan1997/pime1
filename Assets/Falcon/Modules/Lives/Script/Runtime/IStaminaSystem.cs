
/*
 * Author:     VietHQ
 * Email:      viethq@falcongames.com
 * Company:    Falcon Games
 * Date:       2025-06-04
 * Description: 
 */

using System;
using UnityEngine;

namespace Falcon.Modules.Lives.Runtime
{
    /// <summary>
    /// Interface của Hệ thống stamina
    /// </summary>
    public interface IStaminaSystem
    {
        #region Get
        /// <summary>
        /// Lấy toàn bộ data
        /// </summary>
        /// <returns></returns>
        public StaminaData GetStaminaData(DateTime timeNow);
        /// <summary>
        /// Lấy số lượng stamina hiện tại
        /// </summary>
        /// <param name="includeCache"> Có bao gồm cả cache không (cache là stamina đang bị giữ lại khi người chơi bắt đầu chơi game. Sau khi thắng màn, stamina sẽ được cộng lại đủ)</param>
        /// <returns></returns>
        public int GetStaminaQuantity(DateTime timeNow, bool includeCache = false);

        /// <summary>
        /// Lấy số lượng stamina cache hiện tại
        /// </summary>
        /// <returns></returns>
        public int GetStaminaCacheCount();

        /// <summary>
        /// Lấy giá trị stamina tối đa
        /// </summary>
        /// <returns></returns>
        public int GetMaxStamina();

        /// <summary>
        /// Số lượng mỗi lần hồi
        /// </summary>
        /// <returns></returns>
        public int RegenAmount();

        /// <summary>
        /// Thời gian đợi mỗi lần hồi
        /// </summary>
        /// <returns></returns>
        public int RegenIntervalSeconds();

        /// <summary>
        /// Số stamina mỗi lần sử dụng
        /// </summary>
        /// <returns></returns>
        public int StaminaPerUse();

        /// <summary>
        /// Đã đầy stamina chưa.
        /// </summary>
        /// <param name="includeCache">Có bao gồm cả cache không (cache là stamina đang bị giữ lại khi người chơi bắt đầu chơi game. Sau khi thắng màn, stamina sẽ được cộng lại đủ)</param>
        /// <returns></returns>
        public bool IsMaxStamina(DateTime timeNow, bool includeCache = false);

        /// <summary>
        /// Có đang được dùng stamina vô hạn không
        /// </summary>
        /// <param name="timeNow"> Thời điểm gọi hàm </param>
        /// <returns></returns>
        public bool IsUnlimitedStamina(DateTime timeNow);

        /// <summary>
        /// Lấy thời gian còn lại (giây) cho tới lần hồi stamina kế tiếp
        /// </summary>
        /// <param name="timeNow"> Thời điểm gọi hàm </param>
        /// <returns></returns>
        public double SecondsLeftUntilNextRegen(DateTime timeNow);

        /// <summary>
        /// Lấy thời gian còn lại (giây) của stamina vô hạn
        /// </summary>
        /// <param name="timeNow"> Thời điểm gọi hàm </param>
        /// <returns></returns>
        public double UnlimitedStaminaSecondsLeft(DateTime timeNow);

        /// <summary>
        /// Có thể dùng stamina hay không (Đủ stamina để dùng, hoặc đang trong thời gian vô hạn stamina)
        /// </summary>
        /// <param name="timeNow"> Thời điểm gọi hàm </param>
        /// <param name="staminaNeeden"> Số stamina yêu cầu. Nếu để mặc định là -1, sẽ lấy giá trị trong config </param>
        /// <returns></returns>
        public bool CanUseStamina(DateTime timeNow, int staminaNeeden = -1);
        #endregion

        #region Set
        /// <summary>
        /// Sử dụng stamina. Hàm này thường được gọi khi play game, sau khi đã gọi hàm CanUseStamina để kiểm tra.
        /// </summary>
        /// <param name="timeNow"> Thời điểm gọi hàm </param>
        /// <param name="staminaPerUse"> Số stamina yêu cầu. Nếu để mặc định là -1, sẽ lấy giá trị trong config </param>
        public void UseStamina(DateTime timeNow, int staminaPerUse = -1);

        /// <summary>
        /// Cộng lại cache stamina vào dữ liệu của người chơi. Hàm này thường được gọi sau khi người chơi thắng màn chơi, và cần trả lại số stamina đang giữ của người chơi
        /// </summary>
        /// <param name="timeNow"> Thời điểm gọi hàm </param>
        public void ReleaseCacheStamina();

        /// <summary>
        /// Xóa cache stamina. Hàm này thường được gọi sau khi người chơi thua, số stamina đang tạm giữ của người chơi sẽ bị xóa bỏ.
        /// </summary>
        public void ClearCacheStamina();

        /// <summary>
        /// Tăng stamina. Hàm này dùng để cộng trực tiếp stamina vào dữ liệu của người chơi, thường được gọi khi nhận thưởng hoặc mua thành công.
        /// </summary>
        /// <param name="quantity"> Số lượng stamina được cộng </param>
        /// <param name="timeNow"> Thời điểm gọi hàm </param>
        /// <param name="allowOverMax"> Có cho phép vượt qua giá trị tối đa có thể chứa không. Mặc định là không </param>
        public void IncreaseStamina(int quantity, DateTime timeNow, bool allowOverMax = false);

        /// <summary>
        /// Tăng thời gian của "Vô hạn stamina". Trong thời gian này, số stamina sẽ là vô hạn.
        /// </summary>
        /// <param name="seconds"> Thời gian tính theo giây </param>
        /// <param name="timeNow"> Thời điểm gọi hàm </param>
        public void AddUnlimitedStaminaTime(int seconds, DateTime timeNow);

        /// <summary>
        /// Giới hạn lại giá trị của stamina trong khoảng từ 0 đến Max.
        /// </summary>
        public void ClampStamina_0_Max(DateTime timeNow);
        #endregion

        #region Set new config
        public void SetMaxStamina(int newValue, DateTime timeNow);
        public void SetRegenAmount(int newValue);
        public void SetRegenIntervalSeconds(int newValue);
        public void SetStaminaPerUse(int newValue);

        public void ResetMaxStamina(DateTime timeNow);
        public void ResetRegenAmount();
        public void ResetRegenIntervalSeconds();
        public void ResetStaminaPerUse();

        #endregion

        public void RecalculateStaminaByElapsedTime(DateTime timeNow);
    }
}
