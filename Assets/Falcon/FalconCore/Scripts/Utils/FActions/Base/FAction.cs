using System;
using System.Threading;
using Falcon.FalconCore.Scripts.Logs;
using Falcon.FalconCore.Scripts.Services.GameObjs;
using UnityEngine;

namespace Falcon.FalconCore.Scripts.Utils.FActions.Base
{
    public abstract class FAction : IFAction
    {
        public abstract Exception Exception { get;}
        public abstract bool Done { get; }
        
        public virtual void Schedule()
        {
        }

        public virtual void Cancel()
        {
        }

        public abstract void Invoke();
        
        public abstract bool CanInvoke();

        #region Scheduling

        public static void InitFAction()
        {
            CoreLogger.Instance.Info("FAction init complete");

        }

        #endregion
    }
}