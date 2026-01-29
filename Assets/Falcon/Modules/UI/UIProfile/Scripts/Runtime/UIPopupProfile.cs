/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-11
 */

using System;
using System.Collections;
using System.Collections.Generic;
using Falcon.Helpers.EventBus;
using Falcon.Modules.Core.UI.Runtime;
 
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UIPopupProfile : MonoBehaviour
    {
        public List<RectTransform> rectTransformsViewport;
        public Button btnExit;
        public RectTransform rectLoading;
        public RectTransform rectLoadingStats;

       public UIAvatarInfo avatarInfo;
        public UINameStyle uiNameStyle;
        public TextMeshProUGUI txtDate;
        public UITeam uiTeam;

        public UIFriend uiFriend;
        public UIPvp uiPvp;
        public UIProfileLevel uiProfileLevel;


        public List<UIPopupProfileStatsItem> listStatItem;

        public TextMeshProUGUI txtUserId;
        public event Action OnSetUpComplete;
        private int _code = -1;
        public int Code1 => _code;

        protected virtual void Start()
        {
            btnExit.onClick.RemoveAllListeners();
            btnExit.onClick.AddListener(() => { UIWrapper.ClosePopup(transform); });
        }

        protected virtual void OnEnable()
        {
            if (UIProfileWrapper.UIProfileConfig.useStatHighestLevel)
                GameEvent<(Sprite icon, string id, int value)>.Register(
                    Const.EVENT_ON_GET_PROFILE_STATISTIC + "_highestlevel", UpdateUI_Stats, this);
            if (UIProfileWrapper.UIProfileConfig.useStatLongestStreak)
                GameEvent<(Sprite icon, string id, int value)>.Register(
                    Const.EVENT_ON_GET_PROFILE_STATISTIC + "_longeststreak", UpdateUI_Stats, this);
            if (UIProfileWrapper.UIProfileConfig.useStatOneShotWin)
                GameEvent<(Sprite icon, string id, int value)>.Register(
                    Const.EVENT_ON_GET_PROFILE_STATISTIC + "_oneshotwin", UpdateUI_Stats, this);
            GameEvent<int>.Register(Const.EVENT_EDIT_PROFILE_CLICK_SAVE, OnEditProfileSave, this);
        }

        private void SetSizePopup()
        {
            var oriHeights = new List<float> { 1140, 290, 400 };
            var plus = new List<float> { 0, 0, 0 };
            //co pvp hoac friend
            if (uiFriend.gameObject.activeInHierarchy || uiPvp.gameObject.activeInHierarchy)
            {
                plus[1] = 140;
            }

            var countActive = 0;
            if (UIProfileWrapper.UIProfileConfig.useStatHighestLevel) countActive++;
            if (UIProfileWrapper.UIProfileConfig.useStatLongestStreak) countActive++;
            if (UIProfileWrapper.UIProfileConfig.useStatOneShotWin) countActive++;
            if (UIProfileWrapper.UIProfileConfig.useStatHelpsMade) countActive++;
            if (UIProfileWrapper.UIProfileConfig.useStatHelpsReceived) countActive++;

            if (countActive > 3)
            {
                plus[2] = 367.5f;
            }

            plus[0] = plus[1] + plus[2];
            for (int i = 0; i < rectTransformsViewport.Count; i++)
            {
                var size = rectTransformsViewport[i].sizeDelta;
                size.y = oriHeights[i] + plus[i];
                rectTransformsViewport[i].sizeDelta = size;
            }
        }

        protected virtual void OnDisable()
        {
            if (UIProfileWrapper.UIProfileConfig.useStatHighestLevel)
                GameEvent<(Sprite icon, string id, int value)>.Unregister(
                    Const.EVENT_ON_GET_PROFILE_STATISTIC + "_highestlevel", UpdateUI_Stats, this);
            if (UIProfileWrapper.UIProfileConfig.useStatLongestStreak)
                GameEvent<(Sprite icon, string id, int value)>.Unregister(
                    Const.EVENT_ON_GET_PROFILE_STATISTIC + "_longeststreak", UpdateUI_Stats, this);
            if (UIProfileWrapper.UIProfileConfig.useStatOneShotWin)
                GameEvent<(Sprite icon, string id, int value)>.Unregister(
                    Const.EVENT_ON_GET_PROFILE_STATISTIC + "_oneshotwin", UpdateUI_Stats, this);
            GameEvent<int>.Unregister(Const.EVENT_EDIT_PROFILE_CLICK_SAVE, OnEditProfileSave, this);
        }

        private void OnGetFriendshipStatus((int id, int status) obj)
        {
            if (uiFriend != null && obj.id == _code)
            {
                Debug.Log("OnGetFriendshipStatus");
                uiFriend.gameObject.SetActive(true);
                uiFriend.UpdateUI(obj);
                if (obj.status == 1)
                {
                    var isPvpExists = GameRequest<bool>.Request(Const.EVENT_REQUEST_PVP_STATUS);
                    if (isPvpExists)
                    {
                        uiPvp.Setup(_code);
                        uiPvp.gameObject.SetActive(true);
                    }
                }

                SetSizePopup();
            }
        }

        protected virtual void OnEditProfileSave(int obj)
        {
        }

        public virtual void UpdateUI(int code)
        {
            //Cache
            _code = code;
            txtUserId.text = "ID : " + code;

            GetInfo();
            GetStats();
            uiPvp.gameObject.SetActive(false);
            uiFriend.gameObject.SetActive(false);
            SetSizePopup();
            OnSetUpComplete?.Invoke();
        }

        private void UpdateUI_Help(Sprite icon1, string name1, int value1, Sprite icon2, string name2, int value2)
        {
            if (UIProfileWrapper.UIProfileConfig.useStatHelpsReceived)
            {
                var item = listStatItem.Find(x => !x.gameObject.activeInHierarchy);
                var data = (icon1, name1, value1);
                if (item != null)
                {
                    item.gameObject.SetActive(true);
                    item.SetItemData(data);
                }
            }

            if (UIProfileWrapper.UIProfileConfig.useStatHelpsMade)
            {
                var item = listStatItem.Find(x => !x.gameObject.activeInHierarchy);
                var data = (icon2, name2, value2);
                if (item != null)
                {
                    item.gameObject.SetActive(true);
                    item.SetItemData(data);
                }
            }
        }

        protected virtual void GetInfo()
        {
            rectLoading.gameObject.SetActive(true);

            if (uiTeam != null) uiTeam.UpdateUI(_code);

            if (uiProfileLevel != null) uiProfileLevel.UpdateUI(_code);
        }

        protected virtual void GetStats()
        {
            rectLoadingStats.gameObject.SetActive(true);
            foreach (var item in listStatItem) item.gameObject.SetActive(false);

            StartCoroutine(IEGetStats());

            IEnumerator IEGetStats()
            {
                yield return new WaitForEndOfFrame();
                GameEvent<int>.Emit(Const.EVENT_GET_PROFILE_STATISTIC, _code);
                if (UIProfileWrapper.UIProfileConfig.useStatHelpsReceived ||
                    UIProfileWrapper.UIProfileConfig.useStatHelpsMade)
                {
                    GameEvent<(int, Action<Sprite, string, int, Sprite, string, int>)>.Emit(
                        "falcon.modules.clan.get_help_resources_data",
                        (_code, UpdateUI_Help));
                }
            }
        }


        protected virtual void UpdateUI_Stats((Sprite icon, string id, int value) data)
        {
            if (rectLoadingStats.gameObject.activeInHierarchy) rectLoadingStats.gameObject.SetActive(false);

            var item = listStatItem.Find(x => !x.gameObject.activeInHierarchy);
            if (item != null)
            {
                item.gameObject.SetActive(true);
                item.SetItemData(data);
            }
        }
    }
}