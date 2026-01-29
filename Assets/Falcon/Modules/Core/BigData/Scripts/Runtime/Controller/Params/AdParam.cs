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
    public class AdParam : FParam
    {
        public AdType type;
        [NotNull] public string adWhere = UNKNOWN;
        public double adRev;

        [FKey(RemoveIfNull = true)] public string adPrecision;
        [FKey(RemoveIfNull = true)] public string adCountry;
        [FKey(RemoveIfNull = true)] public string adNetwork;
        [FKey(RemoveIfNull = true)] public string adMediation;
        [FKey(RemoveIfNull = true)] public int? currentLevel;
        [FKey(RemoveIfNull = true)] public bool? hasClick;
        [FKey(RemoveIfNull = true)] public double? timeShow;

        public override void CorrectValues()
        {
            adWhere = CheckNonBlank(adWhere, nameof(adWhere));
            currentLevel = CheckNumberNonNegative(currentLevel, nameof(currentLevel));
            timeShow = CheckNumberNonNegative(timeShow, nameof(timeShow));
            adRev = CheckNumberNonNegative(adRev, nameof(adRev));
        }
    }

    [Serializable]
    public class OldCodeSupportAdParam : AdParam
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