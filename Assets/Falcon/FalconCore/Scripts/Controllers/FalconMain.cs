using System;
using System.Collections;
using System.Collections.Generic;
using Falcon.FalconCore.Scripts.Controllers.Interfaces;
using Falcon.FalconCore.Scripts.Logs;
using Falcon.FalconCore.Scripts.Services.GameObjs;
using Falcon.FalconCore.Scripts.Utils.Generics;
using Falcon.FalconCore.Scripts.Utils.Sequences.Core;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditorInternal;
#endif

namespace Falcon.FalconCore.Scripts
{
    public class FalconMain : MonoBehaviour
    {
        public static event EventHandler OnInitComplete;
    }
}