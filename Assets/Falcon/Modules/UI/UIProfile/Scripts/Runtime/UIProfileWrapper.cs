/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-07-10
*/

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Falcon.Helpers.EventBus;
using Falcon.Modules.Core.UI.Runtime;
using UnityEngine;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public static class UIProfileWrapper
    {
        private static List<int> _avatars;
        private static List<int> _frames;
        private static List<int> _badges;
        private static List<int> _styleNames;

        private static UIProfileConfig _uiProfileConfig;
        private static List<int> _listAvatarDefault = null;
        private static List<int> _listAvatarFrameDefault = null;
        private static List<int> _listBadgeDefault = null;
        private static List<int> _listStyleNameDefault = null;

        public static List<int> Avatars => _avatars;
        public static List<int> Frames => _frames;
        public static List<int> Badges => _badges;
        public static List<int> StyleNames => _styleNames;

        public static UIProfileConfig UIProfileConfig => _uiProfileConfig;
        public static List<int> ListAvatarDefault => _listAvatarDefault;
        public static List<int> ListAvatarFrameDefault => _listAvatarFrameDefault;
        public static List<int> ListBadgeDefault => _listBadgeDefault;
        public static List<int> ListStyleNameDefault => _listStyleNameDefault;

        [RuntimeInitializeOnLoadMethod]
        internal static void Init()
        {
            //Config
            if (_uiProfileConfig == null) _uiProfileConfig = Resources.Load<UIProfileConfig>("SO_UIProfile_Config");

            InitInventory();
            //InitListProfileCustomizeDefault();

            GameEvent<int>.Register(Const.EVENT_OPEN_UI, code =>
            {
                UIWrapper.OpenPopup(Const.POPUP_PROFILE, p =>
                {
                    p.GetComponent<UIPopupProfile>().UpdateUI(code);
                });
            }, null);

            GameEvent<int>.Register(Const.EVENT_CLOSE_UI, obj => UIWrapper.ClosePopup(Const.EVENT_OPEN_UI), null);

            GameEvent.Register(Const.EVENT_OPEN_UI_EDIT_NAME_BY_LEADERBOARD, () =>
            {
                UIWrapper.OpenPopup(Const.POPUP_EDIT_PROFILE_NAME, p =>
                {
                    p.GetComponent<UIPopupEditProfileName>().UpdateUI(0);
                });
            }, null);

            GameEvent.Register(Const.EVENT_OPEN_UI_EDIT_NAME_BY_TEAM, () =>
            {
                UIWrapper.OpenPopup(Const.POPUP_EDIT_PROFILE_NAME, p =>
                {
                    p.GetComponent<UIPopupEditProfileName>().UpdateUI(1);
                });
            }, null);
        }

        private static void InitInventory()
        {
            // GameEvent<(string name, List<int> listIndex)>.Register("falcon.modules.inventory.get_resource_profile_rsp", data =>
            // {
            //     switch (data.name)
            //     {
            //         case "inventory_avatar":
            //             _avatars = data.listIndex;
            //             break;
            //         case "inventory_frame":
            //             _frames = data.listIndex;
            //             break;
            //         case "inventory_badge":
            //             _badges = data.listIndex;
            //             break;
            //         case "inventory_style_name":
            //             _styleNames = data.listIndex;
            //             break;
            //     }
            // }, null);

            // GameEvent<string>.Emit("falcon.modules.inventory.get_resource_profile_req", "inventory_avatar");
            // GameEvent<string>.Emit("falcon.modules.inventory.get_resource_profile_req", "inventory_frame");
            // GameEvent<string>.Emit("falcon.modules.inventory.get_resource_profile_req", "inventory_badge");
            // GameEvent<string>.Emit("falcon.modules.inventory.get_resource_profile_req", "inventory_style_name");

            _avatars = GameRequest<List<int>>.Request("falcon.modules.inventory.get_resource_profile_avatar_define");
            _frames = GameRequest<List<int>>.Request("falcon.modules.inventory.get_resource_profile_frame_define");
            _badges = GameRequest<List<int>>.Request("falcon.modules.inventory.get_resource_profile_badge_define");
            _styleNames = GameRequest<List<int>>.Request("falcon.modules.inventory.get_resource_profile_style_name_define");
        }

        private static void InitListProfileCustomizeDefault()
        {
            if (_listAvatarDefault == null)
            {
                _listAvatarDefault = new List<int>();
                for (int i = 0; i < _uiProfileConfig.maxNumberAvatarDefault; i++) _listAvatarDefault.Add(i);
            }

            if (_listAvatarFrameDefault == null)
            {
                _listAvatarFrameDefault = new List<int>();
                for (int i = 0; i < _uiProfileConfig.maxNumberFrameDefault; i++) _listAvatarFrameDefault.Add(i);
            }

            if (_listBadgeDefault == null)
            {
                _listBadgeDefault = new List<int>();
                for (int i = 0; i < _uiProfileConfig.maxNumberBadgeDefault; i++) _listBadgeDefault.Add(i);
            }

            if (_listStyleNameDefault == null)
            {
                _listStyleNameDefault = new List<int>();
                for (int i = 0; i < _uiProfileConfig.maxNumberStyleNameDefault; i++) _listStyleNameDefault.Add(i);
            }
        }

        private static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (name.Length < _uiProfileConfig.minNameLength) return false;
            if (name.Length > _uiProfileConfig.maxNameLength) return false;

            // Return false if name contains any special characters or matches the namePattern
            if (Regex.IsMatch(name, "[\\/:\"*?<>|]")) return false;
            if (!string.IsNullOrEmpty(_uiProfileConfig.namePattern) && Regex.IsMatch(name, $"[{_uiProfileConfig.namePattern}]")) return false;

            if (IsUsingDefaultName(name)) return false;

            return true;
        }

        private static bool IsUsingDefaultName(string name)
        {
            return name.ToLower().Contains("player_") || name.ToLower().Contains("player");
        }

        public static void ChangeName(string newName, Action<bool> onChangeName)
        {
            if (IsValidName(newName))
            {
                onChangeName?.Invoke(true);
                GameEvent.Emit(Const.EVENT_EDIT_PROFILE_CHANGE_NAME_SUCCESS);
            }
            else
            {
                onChangeName?.Invoke(false);
                GameEvent.Emit(Const.EVENT_EDIT_PROFILE_CHANGE_NAME_FAILED);
            }
        }

        public static bool IsAvatarUnlocked(int id)
        {
            return (_avatars != null && _avatars.Contains(id)) || _listAvatarDefault.Contains(id);
        }

        public static bool IsFrameUnlocked(int id)
        {
            return (_frames != null && _frames.Contains(id)) || _listAvatarFrameDefault.Contains(id);
        }

        public static bool IsBadgeUnlocked(int id)
        {
            return (_badges != null && _badges.Contains(id)) || _listBadgeDefault.Contains(id);
        }

        public static bool IsStyleNameUnlocked(int id)
        {
            return (_styleNames != null && _styleNames.Contains(id)) || _listStyleNameDefault.Contains(id);
        }
    }
}
