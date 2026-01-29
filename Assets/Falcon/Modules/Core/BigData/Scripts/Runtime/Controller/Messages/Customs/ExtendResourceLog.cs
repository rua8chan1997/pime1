/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-11-28
 */

using System;
using System.Collections.Generic;
using Falcon.Helpers.Devkit;
using UnityEngine.Scripting;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    /// <summary>
    ///     Class log resource theo cấu trúc bên CSKH hay sử dụng
    /// </summary>
    [Serializable]
    public class ExtendResourceLog : FResourceLog
    {
        public Dictionary<string, object> detail;

        [Preserve]
        public ExtendResourceLog()
        {
        }

        public ExtendResourceLog(ResourceParam param) : base(param)
        {
        }

        public ExtendResourceLog(
            FlowType flowType, string itemType, string currency, string itemId, 
            long amount, long valueBefore,long valueAfter,
            int? currentLevel = null, Dictionary<string, object> detail = null, FParam param = null
        )
        {
            if (param is ResourceParam resourceParam)
            {
                resourceParam.flowType = flowType;
                resourceParam.itemType = itemType;
                resourceParam.currency = currency;
                resourceParam.itemId = itemId;
                resourceParam.amount = amount;
                resourceParam.currentLevel = currentLevel;
                resourceParam.detail = detail;
                resourceParam.valueBefore = valueBefore;
                resourceParam.valueAfter = valueAfter;
                this.param = resourceParam;
            }
            else
            {
                this.param = new OldCodeSupportResourceParam
                {
                    flowType = flowType,
                    itemType = itemType,
                    currency = currency,
                    itemId = itemId,
                    amount = amount,
                    currentLevel = currentLevel,
                    detail = detail,
                    valueBefore = valueBefore,
                    valueAfter = valueAfter,
                    extraMeta = param?.ToDictionary()
                };
            }

            //.Info($"{GetType().Name}:{this.param.ToJson()}");
            this.param.CorrectValues();
        }
    }
}