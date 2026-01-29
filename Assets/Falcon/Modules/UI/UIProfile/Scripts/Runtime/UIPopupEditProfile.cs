using System;
using System.Collections.Generic;
using Falcon.Helpers.EventBus;
using Falcon.Modules.Core.UI.Runtime;
 
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UIPopupEditProfile : MonoBehaviour
    {
        public Button btnExit;
        public Button btnSave;

        public UIPrefabProfileCustomize avatar;
        public UIPrefabProfileCustomize frame;
        public UIPrefabProfileCustomize badge;
        public UIPrefabProfileCustomizeStyleName styleName;

        public InputField inputFieldName;

        public List<Button> btnTabs;
        public List<Tabs> tabs;

        [Serializable]
        public class Tabs
        {
            public RectTransform rectTab;
            public List<RectTransform> lstRectDeactive;
            public List<RectTransform> lstRectActive;

            public void Deactive()
            {
                foreach (var item in lstRectDeactive)
                {
                    item.gameObject.SetActive(true);
                }

                foreach (var item in lstRectActive)
                {
                    item.gameObject.SetActive(false);
                }
            }

            public void Active()
            {
                foreach (var item in lstRectDeactive)
                {
                    item.gameObject.SetActive(false);
                }

                foreach (var item in lstRectActive)
                {
                    item.gameObject.SetActive(true);
                }
            }
        }

        public UISelectAvatar uISelectAvatar;
        public UISelectFrame uiSelectFrame;
        public UISelectBadge uiSelectBadge;
        public UISelectStyleName uiSelectStyleName;

        public int currentAvatarId;

        public int currentFrameId;

        public int currentBadgeId;

        public int currentStyleNameId;

        protected virtual void Awake()
        {
            var config = UIProfileWrapper.UIProfileConfig;
            var useAvatar = config.useAvatar;
            var useFrame = config.useFrame;
            var useBadge = config.useBadge;
            var useStyleName = config.useStyleName;

            foreach (var tab in tabs)
            {
                tab.rectTab.gameObject.SetActive(false);
            }

            if (useAvatar) tabs[0].rectTab.gameObject.SetActive(true);
            if (useFrame) tabs[1].rectTab.gameObject.SetActive(true);
            if (useBadge) tabs[2].rectTab.gameObject.SetActive(true);
            if (useStyleName) tabs[3].rectTab.gameObject.SetActive(true);

            btnTabs[0].gameObject.SetActive(useAvatar);
            btnTabs[1].gameObject.SetActive(useFrame);
            btnTabs[2].gameObject.SetActive(useBadge);
            btnTabs[3].gameObject.SetActive(useStyleName);
        }

        protected virtual void Start()
        {
            btnExit.onClick.RemoveAllListeners();
            btnExit.onClick.AddListener(() =>
            {
                UIWrapper.ClosePopup(transform);
            });

            btnSave.onClick.RemoveAllListeners();
        }

        protected virtual void OnEnable()
        {
            UpdateUI();
        }

        protected virtual void UpdateUI()
        {
            //Cache
            for (int i = 0; i < btnTabs.Count; i++)
            {
                var a = i;
                btnTabs[a].onClick.RemoveAllListeners();
                btnTabs[a].onClick.AddListener(() =>
                {
                    UpdateUI_Info();

                    foreach (var tab in tabs) tab.Deactive();
                    tabs[a].Active();

                    uISelectAvatar.gameObject.SetActive(false);
                    uiSelectFrame.gameObject.SetActive(false);
                    uiSelectBadge.gameObject.SetActive(false);
                    uiSelectStyleName.gameObject.SetActive(false);

                    switch (a)
                    {
                        case 0:
                            uISelectAvatar.gameObject.SetActive(true);
                            uISelectAvatar.UpdateUI(this, currentAvatarId);
                            break;
                        case 1:
                            uiSelectFrame.gameObject.SetActive(true);
                            uiSelectFrame.UpdateUI(this, currentFrameId);
                            break;
                        case 2:
                            uiSelectBadge.gameObject.SetActive(true);
                            uiSelectBadge.UpdateUI(this, currentBadgeId);
                            break;
                        case 3:
                            uiSelectStyleName.gameObject.SetActive(true);
                            uiSelectStyleName.UpdateUI(this, currentStyleNameId);
                            break;
                    }
                });
            }

            //First Open Tab - SelectAvatar
            btnTabs[0].onClick?.Invoke();
        }
        public virtual void UpdateUI_Info()
        {
        }
    }
}
