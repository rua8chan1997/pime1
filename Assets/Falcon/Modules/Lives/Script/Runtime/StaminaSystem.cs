
/*
 * Author:     VietHQ
 * Email:      viethq@falcongames.com
 * Company:    Falcon Games
 * Date:       2025-06-04
 * Description: 
 */

using System.Globalization;
using System;
using UnityEngine;

namespace Falcon.Modules.Lives.Runtime
{
    /// <summary>
    /// Hệ thống stamina
    /// </summary>
    public class StaminaSystem : IStaminaSystem
    {
        private readonly SO_FCM_Stamina_Config _config;
        private readonly StaminaData _staminaData;
        private StaminaNewConfigData _newConfig = new StaminaNewConfigData();
        private int _staminaInCache = 0;

        /// <summary>
        /// Đưa config và data vào để System bắt đầu hoạt động. Data phải là data đã được khởi tạo (Các game tự khởi tạo trước).
        /// </summary>
        /// <param name="config"></param>
        /// <param name="data"></param>
        public StaminaSystem(SO_FCM_Stamina_Config config, StaminaData data, DateTime timeNow, StaminaNewConfigData staminaNewConfigData = null)
        {
            this._config = config;
            _newConfig = staminaNewConfigData;
            if (_newConfig == null)
                _newConfig = new StaminaNewConfigData();

            this._staminaData = data;
            if (this._config.runInBackground == false)
                this._staminaData.LastDecreaseFromMaxTime = timeNow;
        }

        public StaminaData GetStaminaData(DateTime timeNow)
        {
            RecalculateStaminaByElapsedTime(timeNow);
            return _staminaData;
        }
        public int GetStaminaQuantity(DateTime timeNow, bool includeCache = false)
        {
            RecalculateStaminaByElapsedTime(timeNow);
            return this._staminaData.currentStamina + (includeCache ? _staminaInCache : 0);
        }
        public int GetStaminaCacheCount()
        {
            return _staminaInCache;
        }

        #region Get Config Data
        public int GetMaxStamina()
        {
            if (_newConfig.maxStamina != -1)
                return _newConfig.maxStamina;
            return _config.maxStamina;
        }
        public int RegenAmount()
        {
            if (_newConfig.regenAmount != -1)
                return _newConfig.regenAmount;
            return _config.regenAmount;
        }
        public int RegenIntervalSeconds()
        {
            if (_newConfig.regenIntervalSeconds != -1)
                return _newConfig.regenIntervalSeconds;
            return _config.regenIntervalSeconds;
        }
        public int StaminaPerUse()
        {
            if (_newConfig.staminaPerUse != -1)
                return _newConfig.staminaPerUse;
            return _config.staminaPerUse;
        }
        #endregion

        public bool IsMaxStamina(DateTime timeNow, bool includeCache = false)
        {
            RecalculateStaminaByElapsedTime(timeNow);
            return _staminaData.currentStamina + (includeCache ? _staminaInCache : 0) >= GetMaxStamina();
        }

        public bool IsUnlimitedStamina(DateTime timeNow)
        {
            return UnlimitedStaminaSecondsLeft(timeNow) > 0;
        }
        public double SecondsLeftUntilNextRegen(DateTime timeNow)
        {
            if (_staminaData.HasLastDecreaseFromMaxTimeData == false) return 0;

            if (timeNow < _staminaData.LastDecreaseFromMaxTime)
            {
                Debug.LogError("CHEATER!!!");
                _staminaData.LastDecreaseFromMaxTime = timeNow;
                return RegenIntervalSeconds();
            }

            double timeLeft = RegenIntervalSeconds() - (timeNow - _staminaData.LastDecreaseFromMaxTime).TotalSeconds;
            if (timeLeft < 0) timeLeft = 0;
            return timeLeft;// + 1; // Thêm 1s cho an toàn
        }
        public double UnlimitedStaminaSecondsLeft(DateTime timeNow)
        {
            if (_staminaData.UnlimitedEndTime < timeNow) return 0;

            return (_staminaData.UnlimitedEndTime - timeNow).TotalSeconds;// + 1; // Thêm 1s cho an toàn
        }
        public bool CanUseStamina(DateTime timeNow, int staminaNeeden = -1)
        {
            RecalculateStaminaByElapsedTime(timeNow);
            if (staminaNeeden == -1)
                staminaNeeden = StaminaPerUse();
            return (_staminaData.currentStamina >= staminaNeeden || IsUnlimitedStamina(timeNow) == true);
        }

        public void UseStamina(DateTime timeNow, int staminaNeeden = -1)
        {
            RecalculateStaminaByElapsedTime(timeNow);

            if (staminaNeeden == -1)
                staminaNeeden = StaminaPerUse();

            if (IsUnlimitedStamina(timeNow) == false)
            {
                _staminaInCache = staminaNeeden;
                DecreaseStaminaPrivate(staminaNeeden, timeNow);
            }
            else
                _staminaInCache = 0;
        }

        public void ReleaseCacheStamina()
        {
            if (_staminaInCache > 0)
            {
                int temp = _staminaInCache;
                _staminaInCache = 0;
                IncreaseStaminaPrivate(temp);
            }
        }

        public void ClearCacheStamina()
        {
            _staminaInCache = 0;
            StaminaManager.OnUpdateStamina(_config.staminaId, _staminaData);
        }

        public void IncreaseStamina(int quantity, DateTime timeNow, bool allowOverMax = false)
        {
            RecalculateStaminaByElapsedTime(timeNow);
            IncreaseStaminaPrivate(quantity, allowOverMax);
        }

        public void AddUnlimitedStaminaTime(int seconds, DateTime timeNow)
        {
            if (_staminaData.UnlimitedEndTime < timeNow)
                _staminaData.UnlimitedEndTime = timeNow;
            _staminaData.UnlimitedEndTime = _staminaData.UnlimitedEndTime.AddSeconds(seconds);

            StaminaManager.OnUpdateStamina(_config.staminaId, _staminaData);
        }

        public void ClampStamina_0_Max(DateTime timeNow)
        {
            RecalculateStaminaByElapsedTime(timeNow);
            _staminaData.currentStamina = Mathf.Clamp(_staminaData.currentStamina, 0, GetMaxStamina());
        }

        #region Set new config
        public void SetMaxStamina(int newValue, DateTime timeNow)
        {
            if (IsMaxStamina(timeNow) && newValue > GetMaxStamina())
                _staminaData.LastDecreaseFromMaxTime = timeNow;

            _newConfig.maxStamina = newValue;
            StaminaManager.OnUpdateStaminaConfig(_config.staminaId, _staminaData, _newConfig);
        }
        public void SetRegenAmount(int newValue)
        {
            _newConfig.regenAmount = newValue;
            StaminaManager.OnUpdateStaminaConfig(_config.staminaId, _staminaData, _newConfig);
        }
        public void SetRegenIntervalSeconds(int newValue)
        {
            _newConfig.regenIntervalSeconds = newValue;
            StaminaManager.OnUpdateStaminaConfig(_config.staminaId, _staminaData, _newConfig);
        }
        public void SetStaminaPerUse(int newValue)
        {
            _newConfig.staminaPerUse = newValue;
            StaminaManager.OnUpdateStaminaConfig(_config.staminaId, _staminaData, _newConfig);
        }

        public void ResetMaxStamina(DateTime timeNow)
        {
            if (IsMaxStamina(timeNow) && _config.maxStamina > GetMaxStamina())
                _staminaData.LastDecreaseFromMaxTime = timeNow;

            _newConfig.maxStamina = -1;
            StaminaManager.OnUpdateStaminaConfig(_config.staminaId, _staminaData, _newConfig);
        }
        public void ResetRegenAmount()
        {
            _newConfig.regenAmount = -1;
            StaminaManager.OnUpdateStaminaConfig(_config.staminaId, _staminaData, _newConfig);
        }
        public void ResetRegenIntervalSeconds()
        {
            _newConfig.regenIntervalSeconds = -1;
            StaminaManager.OnUpdateStaminaConfig(_config.staminaId, _staminaData, _newConfig);
        }
        public void ResetStaminaPerUse()
        {
            _newConfig.staminaPerUse = -1;
            StaminaManager.OnUpdateStaminaConfig(_config.staminaId, _staminaData, _newConfig);
        }

        #endregion

        #region Private methods. Thực hiện mà không cập nhật lại StaminaData theo thời gian
        public void RecalculateStaminaByElapsedTime(DateTime timeNow)
        {
            // Update Stamina Quantity
            if (IsMaxStaminaPrivate() == false && _staminaData.HasLastDecreaseFromMaxTimeData) // Max rồi thì thoi không update nữa. Còn chưa thì ok update đi
            {
                var elapsed = (timeNow - _staminaData.LastDecreaseFromMaxTime).TotalSeconds;
                var toRegen = (int)(elapsed / RegenIntervalSeconds());

                if (toRegen > 0)
                {
                    _staminaData.LastDecreaseFromMaxTime = _staminaData.LastDecreaseFromMaxTime.AddSeconds(toRegen * RegenIntervalSeconds());
                    IncreaseStaminaPrivate(toRegen * RegenAmount());
                }
            }
        }

        private bool IsMaxStaminaPrivate()
        {
            return _staminaData.currentStamina >= GetMaxStamina();
        }

        private void IncreaseStaminaPrivate(int quantity, bool allowOverMax = false)
        {
            _staminaData.currentStamina += quantity;
            if (allowOverMax == false)
                _staminaData.currentStamina = Mathf.Min(GetMaxStamina(), _staminaData.currentStamina);

            //Thôi không gán cũng được.
            //if (IsMaxStamina() == true)
            //    _staminaData.lastRegenTime = timeNow;

            StaminaManager.OnUpdateStamina(_config.staminaId, _staminaData);
        }
        private void DecreaseStaminaPrivate(int quantity, DateTime timeNow)
        {
            if (_staminaData.currentStamina <= 0)
                return;

            bool isMaxBefore = IsMaxStaminaPrivate();
            _staminaData.currentStamina = Mathf.Max(0, _staminaData.currentStamina - quantity);

            if (isMaxBefore == true && IsMaxStaminaPrivate() == false)
            {
                _staminaData.LastDecreaseFromMaxTime = timeNow;
            }

            StaminaManager.OnUpdateStamina(_config.staminaId, _staminaData);
        }
        #endregion
    }
}
