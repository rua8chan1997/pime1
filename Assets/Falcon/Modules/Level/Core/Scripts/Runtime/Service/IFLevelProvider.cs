/*
 * Author: quanph
 * Email: quanph@falcongames.com
 * Company: Falcon Games
 */
// 2025-06-11


using Falcon.Helpers.Devkit;

namespace Falcon.Modules.Level.Core
{
    public interface IFLevelProvider : IMySingleton
    {
         string GetLevelData(int level);
         string GetLevelParam(string levelData);
         bool IsValidLevelData(string levelData);
    }
}