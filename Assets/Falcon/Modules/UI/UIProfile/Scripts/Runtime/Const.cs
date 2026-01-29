/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-07-2
*/

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class Const
    {
        public const string EVENT_OPEN_UI = "falcon.modules.ui.profile_open";
        public const string EVENT_CLOSE_UI = "falcon.modules.ui.profile_close";
        public const string EVENT_OPEN_UI_MINE = "falcon.modules.ui.profile_open_mine";

        public const string EVENT_IS_USING_DEFAULT_NAME = "falcon.modules.ui.profile.is_using_default_name";
        public const string EVENT_OPEN_UI_EDIT_NAME_BY_LEADERBOARD = "falcon.modules.ui.profile_open_edit_name_by_leaderboard";
        public const string EVENT_OPEN_UI_EDIT_NAME_BY_TEAM = "falcon.modules.ui.profile_open_edit_name_by_team";

        public const string EVENT_EDIT_PROFILE_CHANGE_NAME_SUCCESS = "falcon.modules.ui.edit_profile_change_name_success";
        public const string EVENT_EDIT_PROFILE_CHANGE_NAME_FAILED = "falcon.modules.ui.edit_profile_change_name_failed";
        public const string EVENT_EDIT_PROFILE_CLICK_SAVE = "falcon.modules.ui.edit_profile_click_save";

        public const string EVENT_GET_PROFILE_STATISTIC = "OnProfileClick";
        public const string EVENT_ON_GET_PROFILE_STATISTIC = "OnProfileStatisticUpdate";

        public const string POPUP_PROFILE = "UIPopup_Profile";
        public const string POPUP_EDIT_PROFILE = "UIPopup_EditProfile";
        public const string POPUP_EDIT_PROFILE_NAME = "UIPopup_EditProfileName";
        
        public const string EVENT_SEND_FRIENDSHIP_STATUS = "falcon.modules.friends.send_friendship_status";
        public const string EVENT_RETURN_FRIENDSHIP_STATUS = "falcon.modules.friends.return_friendship_status";
        public const string EVENT_ADD_FRIEND = "falcon.modules.friends.send_friend_request";
        public const string EVENT_REMOVE_FRIEND = "falcon.modules.friends.remove_friend";
        
        public const string EVENT_REQUEST_PVP_STATUS = "falcon.modules.friends.request_pvp_status";
        public const string EVENT_DUEL_PVP = "falcon.modules.friends.duel_pvp";
        
        public const string EVENT_FACEBOOK_EXISTS = "event_facebook_exists";
        public const string EVENT_LOGIN_FACEBOOK = "event_login_facebook";
    }
}
