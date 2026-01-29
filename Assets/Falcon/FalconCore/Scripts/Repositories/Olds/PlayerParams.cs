using System;
using Falcon.FalconAnalytics.Scripts.Enum;
using Falcon.FalconCore.Scripts.Repositories.News;

namespace Falcon.FalconCore.Scripts.Utils.Data
{
    [Obsolete("Use FPlayerInfoRepo instead")]
    public static class PlayerParams
    {
        public static string AccountID
        {
            get { return FPlayerInfoRepo.AccountID; }
            set { FPlayerInfoRepo.AccountID = value; }
        }

        public static DateTime FirstLoginDate => FPlayerInfoRepo.FirstLoginDate;

        public static int MaxPassedLevel
        {
            get { return FPlayerInfoRepo.MaxPassedLevel; }
            set { FPlayerInfoRepo.MaxPassedLevel = value; }
        }


        public static int SessionId => FPlayerInfoRepo.SessionId;
    }
}