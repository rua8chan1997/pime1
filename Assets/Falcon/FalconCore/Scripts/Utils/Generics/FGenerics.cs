using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Falcon.FalconCore.Scripts.Exceptions;
using Falcon.FalconCore.Scripts.Logs;
using Falcon.FalconCore.Scripts.Services.GameObjs;
using UnityEngine;

namespace Falcon.FalconCore.Scripts.Utils.Generics
{
    public static class FGenerics
    {
        public static List<T> GetInstances<T>()
        {

            List<T> result = new List<T>();
            return result;
        }
    }
}