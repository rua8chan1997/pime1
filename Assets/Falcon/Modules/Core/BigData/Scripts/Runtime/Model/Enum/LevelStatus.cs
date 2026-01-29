// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
     
    public enum LevelStatus
    {
        Fail, Pass, ReplayPass, ReplayFail, Skip, Start, ReplayStart
    }

    public static class LevelStatusExtensions
    {
        public static bool IsPass(this LevelStatus levelStatus) => levelStatus == LevelStatus.Pass;
        public static bool IsFail(this LevelStatus levelStatus) => levelStatus == LevelStatus.Fail;
        public static bool IsStart(this LevelStatus levelStatus) => levelStatus == LevelStatus.Start;
        public static bool IsPassAnyKind(this LevelStatus levelStatus)
        {
            if (levelStatus == LevelStatus.Pass || levelStatus == LevelStatus.ReplayPass)
            {
                return true;
            }

            return false;
        }
        public static bool IsFailAnyKind(this LevelStatus levelStatus)
        {
            if (levelStatus == LevelStatus.Fail || levelStatus == LevelStatus.ReplayFail)
            {
                return true;
            }

            return false;
        }
    }
}