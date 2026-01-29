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
    public class InAppParam : FParam
    {
        [NotNull] public string productId = UNKNOWN;
        [NotNull] public string where = UNKNOWN;
        [NotNull] public string isoCurrencyCode = UNKNOWN;
        [NotNull] public string transactionId = UNKNOWN;

        [FKey(RemoveIfNull = true)] [CanBeNull]
        public string purchaseToken;
        [FKey(RemoveIfNull = true)] [CanBeNull]
        public string purchaseMethod;
        [FKey(RemoveIfNull = true)] public int? currentLevel;
        public decimal localizedPrice;

        public override void CorrectValues()
        {
            productId = CheckNonBlank(productId, nameof(productId));
            where = CheckNonBlank(where, nameof(where));
            isoCurrencyCode = CheckNonBlank(isoCurrencyCode, nameof(isoCurrencyCode));
            transactionId = CheckNonBlank(transactionId, nameof(transactionId));

            currentLevel = CheckNumberNonNegative(currentLevel, nameof(currentLevel));
            localizedPrice = CheckNumberNonNegative(localizedPrice, nameof(localizedPrice));
        }
    }

    [Serializable]
    public class OldCodeSupportInAppParam : InAppParam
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