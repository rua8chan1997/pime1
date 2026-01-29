/*
 * Author:     VietHQ
 * Email:      viethq@falcongames.com
 * Company:    Falcon Games
 * Date:       2025-06-05
 * Description: 
 */

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Falcon.Modules.Lives.Runtime
{
    /// <summary>
    /// Thanh hiển thị số stamina, thời gian hồi, ...
    /// </summary>
    public class StaminaBar_Base : MonoBehaviour
    {
        #region MonoBehaviour (Bạn là người dùng module? Ẩn đi cho gọn)

        #region Logic liên quan đến HelpResources (Extra Lives)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void RegisterEventResetExtra()
        {
            resetExtraStamina += ResetExtraData;
        }
        private static void ResetExtraData(int value, string staminaId)
        {
            if (string.IsNullOrEmpty(staminaId))
                staminaId = StaminaManager.StaminaIdDefault();

            if (!_extraValueDic.ContainsKey(staminaId))
                _extraValueDic.Add(staminaId, value);
            else
                _extraValueDic[staminaId] = value;
        }

        // Static state cho phần Extra
        public static Action<int, string> resetExtraStamina = null;
        private static readonly Dictionary<string, int> _extraValueDic = new Dictionary<string, int>();
        #endregion

        #region Behaviour (boilerplate – thường không cần quan tâm)
        [Header("Behaviour Injection")]
        [SerializeReference, Tooltip("Chọn subclass kế thừa từ StaminaBar_Virtual để override logic")]
        private StaminaBar_Virtual _behaviour = new StaminaBar_Virtual();
        private StaminaBar_Virtual Behaviour
        {
            get
            {
                if (_behaviour == null) _behaviour = new StaminaBar_Virtual();
                _behaviour.Bind(this);
                return _behaviour;
            }
        }

        private void Awake() => Behaviour.Awake();

        private void OnEnable()
        {
            resetExtraStamina += ResetExtraUI;
            ResetExtraUI(staminaId: _staminaId);

            StaminaManager.onUpdateStaminaAction += OnUpdateStamina;

            if (_countdownController != null)
            {
                _countdownController.onAutoCompleteAction = () =>
                {
                    OnUpdateStamina(_staminaId, StaminaManager.GetStaminaData(_staminaId));
                };
            }

            // Trigger cập nhật ngay khi enable
            OnUpdateStamina(_staminaId, StaminaManager.GetStaminaData(_staminaId));

            Behaviour.OnEnable();
        }

        private void OnDisable()
        {
            resetExtraStamina -= ResetExtraUI;
            StaminaManager.onUpdateStaminaAction -= OnUpdateStamina;
            Behaviour.OnDisable();
        }

        private void OnDestroy() => Behaviour.OnDestroy();
        private void Update() => Behaviour.Update();
        private void LateUpdate() => Behaviour.LateUpdate();
        private void FixedUpdate() => Behaviour.FixedUpdate();
        #endregion

        #region Fields & API
        [Header("Id của stamina được ghi trong config")]
        [SerializeField] private string _staminaId;

        [Header("Hiển thị có bao gồm cache hay không")]
        [SerializeField] private bool _includeCache = false;
        public bool IncludeCache
        {
            get => _includeCache;
            set
            {
                _includeCache = value;
                OnUpdateStamina(_staminaId, StaminaManager.GetStaminaData(_staminaId));
            }
        }

        [SerializeField] private TextMeshProUGUI _valueTMP;
        [SerializeField] private GameObject _infObj;
        [SerializeField] private GameObject _plusObj;
        [SerializeField] private GameObject _fullTMP;
        [SerializeField] private CountdownTmpBasic _countdownController;
        [SerializeField] private GameObject _extraObj;
        [SerializeField] private TextMeshProUGUI _extraTmp;

        // Callback nội bộ để nhận reset extra
        /*private void ResetExtraUI(int value = 0, string staminaId = "")
        {
            if (string.IsNullOrEmpty(staminaId))
                staminaId = StaminaManager.StaminaIdDefault();

            if (this == null || gameObject == null || staminaId != _staminaId) return;

            if (!_extraValueDic.ContainsKey(staminaId))
                _extraValueDic.Add(staminaId, true);

            if (_extraObj != null) _extraObj.SetActive(_extraValue > 0);
            if (_extraTmp != null) _extraTmp.text = _extraValue.ToString();
        }*/
        #endregion

        #endregion

        #region Public API bridging
        private void ResetExtraUI(int value = -1, string staminaId = "")
        {
            if (string.IsNullOrEmpty(staminaId))
                staminaId = StaminaManager.StaminaIdDefault();
            
            if (staminaId == _staminaId)
            {
                if (_extraValueDic.ContainsKey(staminaId) == true)
                    value = _extraValueDic[staminaId];
                Behaviour.ResetExtraUI(value);
            }
        }
        private void OnUpdateStamina(string staminaId, StaminaData data) => Behaviour.OnUpdateStamina(staminaId, data);
        public void OnClick() => Behaviour.OnClick();
        #endregion

        #region Virtual (logic override được inject. Nếu muốn thay đổi, override class này)
        [Serializable]
        public class StaminaBar_Virtual
        {
            protected StaminaBar_Base _owner;

            public void Bind(StaminaBar_Base owner)
            {
                if (_owner == null) _owner = owner;
            }

            // Wrapped properties (SerializeField => get-only)
            protected string StaminaId => _owner._staminaId;
            protected bool IncludeCache => _owner.IncludeCache;
            protected TMP_Text ValueTMP => _owner._valueTMP;
            protected GameObject InfObj => _owner._infObj;
            protected GameObject PlusObj => _owner._plusObj;
            protected GameObject FullTMP => _owner._fullTMP;
            protected CountdownTmpBasic CountdownController => _owner._countdownController;
            protected GameObject ExtraObj => _owner._extraObj;
            protected TMP_Text ExtraTmp => _owner._extraTmp;

            // Unity lifecycle
            public virtual void Awake() { }
            public virtual void OnDestroy() { }
            public virtual void OnEnable() { }
            public virtual void OnDisable() { }
            public virtual void Update() { }
            public virtual void LateUpdate() { }
            public virtual void FixedUpdate() { }

            // Update view theo dữ liệu stamina
            public virtual void OnUpdateStamina(string staminaId, StaminaData data)
            {
                if (_owner == null || _owner.gameObject == null || staminaId != StaminaId) return;

                if (StaminaManager.IsUnlimitedStamina(StaminaId))
                {
                    if (ValueTMP) ValueTMP.gameObject.SetActive(false);
                    if (InfObj) InfObj.SetActive(true);
                    if (FullTMP) FullTMP.SetActive(false);
                    if (PlusObj) PlusObj.SetActive(false);

                    var secLeft = StaminaManager.UnlimitedStaminaSecondsLeft(StaminaId);
                    if (CountdownController)
                    {
                        CountdownController.gameObject.SetActive(secLeft > 0);
                        CountdownController.InitTimeAndAutoCountdown(secLeft);
                    }
                }
                else
                {
                    if (ValueTMP)
                    {
                        ValueTMP.gameObject.SetActive(true);
                        bool showCache = IncludeCache && !StaminaManager.IsMaxStamina(StaminaId);
                        ValueTMP.text = StaminaManager.GetStaminaQuantity(StaminaId, showCache).ToString();
                    }

                    if (InfObj) InfObj.SetActive(false);

                    bool isMax = StaminaManager.IsMaxStamina(StaminaId, IncludeCache);
                    if (FullTMP) FullTMP.SetActive(isMax);
                    if (PlusObj) PlusObj.SetActive(!isMax);

                    if (CountdownController)
                    {
                        if (isMax)
                        {
                            CountdownController.gameObject.SetActive(false);
                        }
                        else
                        {
                            var secLeft = StaminaManager.SecondsLeftUntilNextRegen(StaminaId);
                            CountdownController.gameObject.SetActive(secLeft > 0);
                            CountdownController.InitTimeAndAutoCountdown(secLeft);
                        }
                    }
                }
            }

            // Nếu value = -1, nghĩa là chưa lấy được data hoặc chưa có tính năng help resources của clan (extra lives)
            public virtual void ResetExtraUI(int value = -1)
            {
                if (ExtraObj != null) ExtraObj.SetActive(value > 0);
                if (ExtraTmp != null) ExtraTmp.text = value.ToString();
            }

            public virtual void OnClick()
            {
                Debug.Log("OnClick ở đây. Cần thì override đi!");
            }
        }
        #endregion
    }
}
