/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-12
 */

using System;
using System.Collections.Generic;
using Falcon.Helpers.Devkit;
using Newtonsoft.Json;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    [Serializable]
    public abstract class PlainLog : MonoBehaviour
    {

        [JsonIgnore] public long CreatedTime;

        public virtual string Event => GetType().Name;

        public virtual Dictionary<string, object> ToDictionary()
        {
            return FKeyService.Encode(this);
        }

        public virtual void Send()
        {
        }
        
        public virtual void SendNow()
        {
        }
    }
}