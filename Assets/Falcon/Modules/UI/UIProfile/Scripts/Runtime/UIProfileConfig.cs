/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-20
 */

 
using UnityEngine;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UIProfileConfig : ScriptableObject
    {
        public int minNameLength = 3;
        public int maxNameLength = 20;
        public string namePattern = "!@#,";

        public int idAvatarFacebook = -1;

        public bool useAvatar = true;
        public bool useFrame = true;
        public bool useBadge = false;
        public bool useStyleName = false;

        public int maxNumberAvatarDefault = 9;

        [Range(1, 25)] public int maxNumberFrameDefault = 6;
        [Range(1, 25)] public int maxNumberBadgeDefault = 1;
        [Range(1, 25)] public int maxNumberStyleNameDefault = 1;

        public bool useStatHighestLevel = true;
        public bool useStatLongestStreak = true;
        public bool useStatOneShotWin = true;
        public bool useStatHelpsReceived = true;
        public bool useStatHelpsMade = true;

        public bool useModuleFriend = true;
        
        public bool useModuleCountry = true;
    }
}