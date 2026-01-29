/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2026-01-08
 */
using System;
using System.Collections.Generic;
using Falcon.Helpers.Devkit;
using JetBrains.Annotations;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    [Serializable]
    public class FunnelParam : FParam
    {
        [NotNull] public string action = UNKNOWN;
        [NotNull] public string funnelName = UNKNOWN;
        public int priority;

        [FKey(RemoveIfNull = true)] public int? currentLevel;

        public override void CorrectValues()
        {
            action = CheckNonBlank(action, nameof(action));
            funnelName = CheckNonBlank(funnelName, nameof(funnelName));
            currentLevel = CheckNumberNonNegative(currentLevel, nameof(currentLevel));
            priority = CheckNumberNonNegative(priority, nameof(priority));
        }
    }

    [Serializable]
    public class OldCodeSupportFunnelParam : FunnelParam
    {
        [FKey(RemoveIfNull = true)] [CanBeNull]
        public Dictionary<string, object> extraMeta = null;

        public override Dictionary<string, object> ToDictionary()
        {
            var dictionary = base.ToDictionary();
            dictionary.Remove(nameof(extraMeta));
            if (extraMeta == null) return dictionary;

            foreach (var (key, value) in extraMeta) dictionary.PutIfAbsentAndNotNull(key, value);
            return dictionary;
        }
    }
}