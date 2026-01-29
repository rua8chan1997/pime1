/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-12
 */

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEngine.Serialization;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    [Serializable]
    public abstract class AFalconLog : PlainLog
    {
        [FormerlySerializedAs("apiId")] public int logTypeCreateId;
        public int logTypeSendId;
        public string uuid = Guid.NewGuid().ToString();
        public string createdDateLocal;

        public override void Send()
        {
            base.Send();
        }

        public override void SendNow()
        {
            base.SendNow();
        }

        [Conditional("FALCON_LOG_DEBUG")]
        protected void LogParams(params object[] parameters)
        {
            var builder = new StringBuilder(GetType().Name).Append(" : [ ");
            foreach (var parameter in parameters)
                if (parameter == null) builder.Append("null | ");
                else
                    builder.Append(parameter).Append(" | ");

            if (parameters.Length > 0) builder.Length -= 2;

            builder.Append("]");
            //.Info(builder.ToString());
        }
        
        [Obsolete]
        protected double CheckNumberNonNegative(double i, string fieldName)
        {
            if (i >= 0) return i;
            UnityEngine.Debug.LogError(
                $"Dwh Log invalid field: the value of field {fieldName} of {GetType().Name.Substring(3)} must be non-negative, input value '{i}'");
            return 0;
        }
    }
}