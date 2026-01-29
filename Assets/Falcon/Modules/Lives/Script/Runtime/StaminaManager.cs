
/*
 * Author:     VietHQ
 * Email:      viethq@falcongames.com
 * Company:    Falcon Games
 * Date:       2025-06-05
 * Description: 
 */

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Falcon.Modules.Lives.Runtime
{
    /// <summary>
    /// Static class quản lý một hoặc nhiều StaminaSystem.
    /// </summary>
    public static class StaminaManager
    {
        #region Đừng quan tâm quá nhiều. Rảnh thì đọc cho hiểu luồng thui

        private static SO_FCM_Stamina_Config[] _staminaConfigs;
        private static Dictionary<string, IStaminaSystem> _staminaSystemsDictionary = new Dictionary<string, IStaminaSystem>();

        //Khởi tạo Stamina Manager trước khi load Scene - Một lần duy nhất
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitStaminaManager()
        {
            _staminaConfigs = Resources.LoadAll<SO_FCM_Stamina_Config>("StaminaSO");
        }
        /// <summary>
        /// Load Data
        /// </summary>
        /// <param name="staminaId"></param>
        /// <param name="staminaData"> Nếu truyền vào null, thì là khởi tạo dựa vào config </param>
        public static void LoadData(string staminaId, StaminaData staminaData = null, StaminaNewConfigData staminaNewConfigData = null)
        {
            for (int i = 0; i < _staminaConfigs.Length; i++)
                if (_staminaConfigs[i].staminaId == staminaId) 
                {
                    
                    if (staminaData == null)
                        staminaData = new StaminaData(_staminaConfigs[i].startStamina);

                    StaminaSystem system = new StaminaSystem(_staminaConfigs[i], staminaData, GetDateTimeNow(), staminaNewConfigData);
                    if (_staminaSystemsDictionary.ContainsKey(staminaId) == false)
                        _staminaSystemsDictionary.Add(staminaId, system);
                    else
                        _staminaSystemsDictionary[staminaId] = system;

                    RecalculateStaminaByElapsedTime(staminaId);
                    OnUpdateStamina(staminaId, staminaData);
                    break;
                }
        }

        #region Custom Selector
        private static IStaminaManagerCustom _custom;
        public static bool Registed()
        {
            return _custom != null;
        }
        public static void Register(IStaminaManagerCustom custom)
        {
            _custom = custom;
        }
        private static void CheckRegistered()
        {
#if UNITY_EDITOR
            if (_custom == null)
                Debug.LogWarning("[Stamina] IStaminaManagerCustom chưa được đăng ký!");
#endif
        }
        // Load data
        /*public static void LoadAllData()
        {
            CheckRegistered();
            _custom?.LoadAllData();
        }*/
        // Save data
        private static void SaveData(string staminaId, StaminaData staminaData)
        {
            CheckRegistered();
            _custom?.SaveData(staminaId, staminaData);
        }
        // Save new config
        private static void SaveNewConfig(string staminaId, StaminaNewConfigData configData)
        {
            CheckRegistered();
            _custom?.SaveNewConfig(staminaId, configData);
        }
        // Get time now
        internal static DateTime GetDateTimeNow()
        {
            CheckRegistered();
            return _custom?.GetDateTimeNow() ?? DateTime.UtcNow;
        }

        internal static string StaminaIdDefault()
        {
            CheckRegistered();
            return _custom?.StaminaIdDefault() ?? "lives";
        }
        #endregion

        #region Event
        public static UnityAction<string, StaminaData> onUpdateStaminaAction;
        /// <summary>
        /// Gọi khi Update Stamina, hoặc nhận được Data từ Server
        /// </summary>
        /// <param name="staminaId"></param>
        /// <param name="data"></param>
        internal static void OnUpdateStamina(string staminaId, StaminaData data)
        {
            if (onUpdateStaminaAction != null)
            {
                onUpdateStaminaAction(staminaId, data);
            }
            SaveData(staminaId, data);
        }
        internal static void OnUpdateStaminaConfig(string staminaId, StaminaData data, StaminaNewConfigData configData)
        {
            if (onUpdateStaminaAction != null)
            {
                onUpdateStaminaAction(staminaId, data);
            }
            SaveNewConfig(staminaId, configData);
        }
        #endregion

        /// <summary>
        /// Cập nhật lại số lượng Stamina sau một khoảng thời gian chờ. Được gọi trước khi hiển thị
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        private static void RecalculateStaminaByElapsedTime(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.RecalculateStaminaByElapsedTime(GetDateTimeNow());
        }

        #endregion

        #region For User. Tất cả đều truyền vào staminaId, vì quản lý nhiều hệ thống stamina cùng lúc nên cần phân biệt.
        /// <summary>
        /// Lấy toàn bộ data
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <returns> Trả về 1 cục data </returns>
        public static StaminaData GetStaminaData(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.GetStaminaData(GetDateTimeNow());
            return null;
        }

        /// <summary>
        /// Lấy số lượng stamina hiện tại
        /// </summary>
        /// <param name="includeCache"> Có bao gồm cả cache không (cache là stamina đang bị giữ lại khi người chơi bắt đầu chơi game. Sau khi thắng màn, stamina sẽ được cộng lại đủ)</param>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <returns> Số lượng stamina hiện tại </returns>
        public static int GetStaminaQuantity(string staminaId = "", bool includeCache = false)
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.GetStaminaQuantity(GetDateTimeNow(), includeCache);
            return 0;
        }

        /// <summary>
        /// Lấy số lượng stamina cache hiện tại
        /// </summary>
        /// <returns></returns>
        public static int GetStaminaCacheCount(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.GetStaminaCacheCount();
            return 0;
        }

        /// <summary>
        /// Lấy giá trị stamina tối đa
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <returns> Stamina tối đa </returns>
        public static int GetMaxStamina(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.GetMaxStamina();
            return 0;
        }

        /// <summary>
        /// Số lượng mỗi lần hồi
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <returns> Số lượng mỗi lần hồi </returns>
        public static int RegenAmount(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.RegenAmount();
            return 0;
        }

        /// <summary>
        /// Thời gian đợi mỗi lần hồi
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <returns> Thời gian đợi mỗi lần hồi </returns>
        public static int RegenIntervalSeconds(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.RegenIntervalSeconds();
            return 0;
        }

        /// <summary>
        /// Số stamina mỗi lần sử dụng
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <returns> Số stamina mỗi lần sử dụng </returns>
        public static int StaminaPerUse(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.StaminaPerUse();
            return 0;
        }

        /// <summary>
        /// Đã đầy stamina chưa.
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <param name="includeCache">Có bao gồm cả cache không (cache là stamina đang bị giữ lại khi người chơi bắt đầu chơi game. Sau khi thắng màn, stamina sẽ được cộng lại đủ)</param>
        /// <returns> Đầy chưa? </returns>
        public static bool IsMaxStamina(string staminaId = "", bool includeCache = false)
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.IsMaxStamina(GetDateTimeNow(), includeCache);
            return false;
        }

        /// <summary>
        /// Có đang được dùng stamina vô hạn không
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <returns></returns>
        public static bool IsUnlimitedStamina(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.IsUnlimitedStamina(GetDateTimeNow());
            return false;
        }

        /// <summary>
        /// Lấy thời gian còn lại (giây) cho tới lần hồi stamina kế tiếp
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <returns> Số giây </returns>
        public static double SecondsLeftUntilNextRegen(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.SecondsLeftUntilNextRegen(GetDateTimeNow());
            return -1;
        }

        /// <summary>
        /// Lấy thời gian còn lại (giây) của stamina vô hạn
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <returns> Số giây </returns>
        public static double UnlimitedStaminaSecondsLeft(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.UnlimitedStaminaSecondsLeft(GetDateTimeNow());
            return -1;
        }

        /// <summary>
        /// Có thể dùng stamina hay không (Đủ stamina để dùng, hoặc đang trong thời gian vô hạn stamina)
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <param name="staminaNeeden"> Số stamina yêu cầu. Nếu để mặc định là -1, sẽ lấy giá trị trong config </param>
        /// <returns></returns>
        public static bool CanUseStamina(string staminaId = "", int staminaNeeded = -1)
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                return system.CanUseStamina(GetDateTimeNow(), staminaNeeded);
            return false;
        }

        /// <summary>
        /// Sử dụng stamina. Hàm này thường được gọi khi play game, sau khi đã gọi hàm CanUseStamina để kiểm tra.
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <param name="staminaPerUse"> Số stamina yêu cầu. Nếu để mặc định là -1, sẽ lấy giá trị trong config </param>
        public static void UseStamina(string staminaId = "", int staminaPerUse = -1)
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.UseStamina(GetDateTimeNow(), staminaPerUse);
        }

        /// <summary>
        /// Cộng lại cache stamina vào dữ liệu của người chơi. Hàm này thường được gọi sau khi người chơi thắng màn chơi, và cần trả lại số stamina đang giữ của người chơi
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        public static void ReleaseCacheStamina(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.ReleaseCacheStamina();
        }

        /// <summary>
        /// Xóa cache stamina. Hàm này thường được gọi sau khi người chơi thua, số stamina đang tạm giữ của người chơi sẽ bị xóa bỏ.
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        public static void ClearCacheStamina(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.ClearCacheStamina();
        }

        /// <summary>
        /// Tăng stamina. Hàm này dùng để cộng trực tiếp stamina vào dữ liệu của người chơi, thường được gọi khi nhận thưởng hoặc mua thành công.
        /// </summary>
        /// <param name="quantity"> Số lượng stamina được cộng </param>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        /// <param name="allowOverMax"> Có cho phép vượt qua giá trị tối đa có thể chứa không. Mặc định là không </param>
        public static void IncreaseStamina(int quantity, string staminaId = "", bool allowOverMax = false)
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.IncreaseStamina(quantity, GetDateTimeNow(), allowOverMax);
        }

        /// <summary>
        /// Tăng thời gian của "Vô hạn stamina" (Chỉ nên được gọi khi bạn đảm bảo hàm GetDateTimeNow() trả về đúng không cheathack). Trong thời gian này, số stamina sẽ là vô hạn.
        /// </summary>
        /// <param name="seconds"> Thời gian tính theo giây </param>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        public static void AddUnlimitedStaminaTime(int seconds, string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.AddUnlimitedStaminaTime(seconds, GetDateTimeNow());
        }

        /// <summary>
        /// Giới hạn lại giá trị của stamina trong khoảng từ 0 đến Max.
        /// </summary>
        /// <param name="staminaId"> Nếu để trống, sẽ tự lấy ID mặc định từ hàm IStaminaManagerCustom.StaminaIdDefault() </param>
        public static void ClampStamina_0_Max(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.ClampStamina_0_Max(GetDateTimeNow());
        }
        #endregion

        #region For User: Set lại config cho riêng tài khoản này
        public static void SetNewConfig_MaxStamina(int newValue, string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.SetMaxStamina(newValue, GetDateTimeNow());
        }
        public static void SetNewConfig_RegentAmount(int newValue, string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.SetRegenAmount(newValue);
        }
        public static void SetNewConfig_RegenIntervalSeconds(int newValue, string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.SetRegenIntervalSeconds(newValue);
        }
        public static void SetNewConfig_StaminaPerUse(int newValue, string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.SetStaminaPerUse(newValue);
        }

        public static void ResetConfig_MaxStamina(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.ResetMaxStamina(GetDateTimeNow());
        }
        public static void ResetConfig_RegenAmount(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.ResetRegenAmount();
        }
        public static void ResetConfig_RegenIntervalSeconds(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.ResetRegenIntervalSeconds();
        }
        public static void ResetConfig_StaminaPerUse(string staminaId = "")
        {
            if (staminaId == "")
                staminaId = StaminaIdDefault();
            if (_staminaSystemsDictionary.TryGetValue(staminaId, out var system))
                system.ResetStaminaPerUse();
        }

        #endregion
    }
}
