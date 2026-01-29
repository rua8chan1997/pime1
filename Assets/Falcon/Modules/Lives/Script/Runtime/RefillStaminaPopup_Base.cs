
/*
 * Author:     VietHQ
 * Email:      viethq@falcongames.com
 * Company:    Falcon Games
 * Date:       2025-06-06
 * Description: 
 */

using System;
using TMPro;
using UnityEngine;

namespace Falcon.Modules.Lives.Runtime
{
    public class RefillStaminaPopup_Base : MonoBehaviour
    {
        [Header("Id của stamina được ghi trong config")]
        [SerializeField] private string _staminaId = "";
        [Header("Hiển thị có bao gồm cache hay không")]
        [SerializeField] private bool _includeCache = false;
        public bool IncludeCache
        {
            get => _includeCache; set
            {
                _includeCache = value;
                OnUpdateStamina(_staminaId, StaminaManager.GetStaminaData(_staminaId));
            }
        }

        [SerializeField] private CountdownTmpBasic _countdownController;
        [SerializeField] private TextMeshProUGUI _quantityTmp;
        [SerializeField] private GameObject _infinityObject;
        [SerializeField] private GameObject _nextLiveTimeTmpObj;

        [Header("Muốn override các hàm? Viết 1 class kế thừa RefillStaminaPopup_Virtual, và chọn nó ở đây")]
        [SerializeReference] private RefillStaminaPopup_Virtual _behaviour = new RefillStaminaPopup_Virtual();
        private RefillStaminaPopup_Virtual Behaviour()
        {
            _behaviour.Bind(this);
            return _behaviour;
        }

        #region Các hàm này được implement cụ thể trong behaviour
        void Awake()
        {
            Behaviour().Awake();
        }

        void OnDestroy()
        {
            Behaviour().OnDestroy();
        }

        void OnEnable()
        {
            Behaviour().OnEnable();
        }

        void OnDisable()
        {
            Behaviour().OnDisable();
        }

        void OnUpdateStamina(string staminaId, StaminaData data)
        {
            Behaviour().OnUpdateStamina(staminaId, data);
        }

        public void CloseOnClick()
        {
            Behaviour().CloseOnClick();
        }

        public void RefillSuccess(int quantity = -1)
        {
            Behaviour().RefillSuccess(quantity);
        }
        #endregion

        [Serializable]
        public class RefillStaminaPopup_Virtual
        {
            protected RefillStaminaPopup_Base _owner; // Owner

            protected string StaminaId => _owner._staminaId;
            protected bool IncludeCache => _owner.IncludeCache;
            protected CountdownTmpBasic CountdownController => _owner._countdownController;
            protected TMP_Text QuantityTMP => _owner._quantityTmp;
            protected GameObject InfObj => _owner._infinityObject;
            protected GameObject NextLiveTimeTmpObj => _owner._nextLiveTimeTmpObj;

            public void Bind(RefillStaminaPopup_Base owner) => _owner = owner;

            public virtual void Awake()
            {

            }
            public virtual void OnDestroy()
            {

            }

            public virtual void OnEnable()
            {
                StaminaManager.onUpdateStaminaAction += _owner.OnUpdateStamina;
                //Giả sử không có gì thay đổi, vẫn cần reset UI
                _owner.OnUpdateStamina(StaminaId, StaminaManager.GetStaminaData(StaminaId));
                if (CountdownController != null)
                    CountdownController.onAutoCompleteAction = () =>
                    {
                        _owner.OnUpdateStamina(StaminaId, StaminaManager.GetStaminaData(StaminaId));
                    };
            }

            public virtual void OnDisable()
            {
                StaminaManager.onUpdateStaminaAction -= _owner.OnUpdateStamina;
            }

            public virtual void OnUpdateStamina(string staminaId, StaminaData data)
            {
                if (_owner == null || _owner.gameObject == null || staminaId != StaminaId) return;

                if (InfObj != null)
                    InfObj.SetActive(StaminaManager.IsUnlimitedStamina(StaminaId));
                if (QuantityTMP != null)
                    QuantityTMP.gameObject.SetActive(StaminaManager.IsUnlimitedStamina(StaminaId) == false);
                if (NextLiveTimeTmpObj != null)
                    NextLiveTimeTmpObj.SetActive(StaminaManager.IsUnlimitedStamina(StaminaId) == false && StaminaManager.IsMaxStamina(StaminaId, IncludeCache) == false);

                if (CountdownController != null)
                {
                    CountdownController.gameObject.SetActive((StaminaManager.IsMaxStamina(StaminaId, IncludeCache) == false) ||
                        (StaminaManager.IsUnlimitedStamina(StaminaId) == true));

                    if (StaminaManager.IsMaxStamina(StaminaId, IncludeCache) == false)
                        CountdownController.InitTimeAndAutoCountdown(StaminaManager.SecondsLeftUntilNextRegen(StaminaId));
                    else if (StaminaManager.IsUnlimitedStamina(StaminaId) == true)
                        CountdownController.InitTimeAndAutoCountdown(StaminaManager.UnlimitedStaminaSecondsLeft(StaminaId));
                    else
                        CountdownController.ResetAndStop();
                }

                if (QuantityTMP != null)
                    QuantityTMP.text = StaminaManager.GetStaminaQuantity(StaminaId, IncludeCache) + "";
            }

            public virtual void CloseOnClick()
            {
                Debug.Log("Close OnClick ở đây. Cần thì override đi!");
                _owner.gameObject.SetActive(false);
            }

            /// <summary>
            /// Refill thành công
            /// </summary>
            /// <param name="quantity">Số lượng. quantity = -1 là refill full</param>
            public virtual void RefillSuccess(int quantity = -1)
            {
                if (StaminaManager.IsMaxStamina(StaminaId, IncludeCache) == true)
                {
                    Debug.LogError("FULL -> Failed");
                    return;
                }

                if (quantity == -1)
                    quantity = StaminaManager.GetMaxStamina(StaminaId);
                StaminaManager.IncreaseStamina(quantity, StaminaId);
            }
        }
    }
}
