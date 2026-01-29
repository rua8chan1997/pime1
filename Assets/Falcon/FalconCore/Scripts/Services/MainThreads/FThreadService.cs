using System;
using System.Threading;
using Falcon.FalconCore.Scripts.Logs;
using Falcon.FalconCore.Scripts.Services.GameObjs;
using Falcon.FalconCore.Scripts.Utils.FActions.Base;
using Falcon.FalconCore.Scripts.Utils.FActions.Variances.Starts;
using UnityEngine;

namespace Falcon.FalconCore.Scripts.Services.MainThreads
{
    public class FThreadService : IPioneerService
    {
        public static int? MainThreadId { get; private set; }
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void Init()
        {
            MainThreadId = Thread.CurrentThread.ManagedThreadId;
            FGameObj.OnUpdate += ( ignored1, ignored2 ) =>
            {
                MainThreadAction result;
            };
            CoreLogger.Instance.Info("FThreadService init complete");

        }

        public void OnPreContinue()
        {
            MainThreadId = Thread.CurrentThread.ManagedThreadId;
        }
    }
    
    public class MainThreadAction : ChainAction
    {
        public MainThreadAction(IContinuableAction baseAction) : base(baseAction)
        {
        }

        public MainThreadAction(Action baseAction) : base(new UnitAction(baseAction))
        {
        }

        public override void Invoke()
        {
            if (Thread.CurrentThread.ManagedThreadId == FThreadService.MainThreadId)
            {
                base.Invoke();
            }
            else
            {
            }
        }
    }
    
    public class MainThreadAction<T> : MainThreadAction
    {
        public MainThreadAction(IContinuableAction<T> baseAction) : base(baseAction)
        {
        }

        public MainThreadAction(Func<T> baseAction) : base(new UnitAction<T>(baseAction))
        {
        }


        public T Result => ((IContinuableAction<T>)BaseAction).Result;
    }
}