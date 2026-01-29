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
    public class ResourceParam : FParam
    {
        public FlowType flowType;
        [NotNull] public string itemType= UNKNOWN;
        [NotNull] public string currency= UNKNOWN;
        [NotNull] public string itemId= UNKNOWN;
        public long amount;

        [FKey(RemoveIfNull = true)] public int? currentLevel;
        [FKey(RemoveIfNull = true)] public long? valueBefore;
        [FKey(RemoveIfNull = true)] public long? valueAfter;
        [FKey(RemoveIfNull = true)] [CanBeNull]
        public Dictionary<string, object> detail;

        public override void CorrectValues()
        {
            itemType = CheckNonBlank(itemType, nameof(itemType));
            currency = CheckNonBlank(currency, nameof(currency));
            itemId = CheckNonBlank(itemId, nameof(itemId));
            currentLevel = CheckNumberNonNegative(currentLevel, nameof(currentLevel));
            amount = CheckNumberNonNegative(amount, nameof(amount));
        }
    }

    [Serializable]
    public class OldCodeSupportResourceParam : ResourceParam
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