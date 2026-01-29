namespace Game.Tutorial
{
    using System;
    using Falcon.Modules.Level.Core;
    using UnityEngine;
    
    [Serializable]
    public abstract class ATutorialData
    {
        [SerializeField] private string _controllerClassName;

        public abstract bool IsShowTutorial();
        public abstract bool IsTutorialCompleted();
        public abstract void MarkTutorialCompleted();

        public ATutorialController GetController()
        {
            Type instanceType = Type.GetType($"Game.Tutorial.{_controllerClassName}");
            if (instanceType == null)
            {
                throw new Exception("cannot find controller class " + _controllerClassName);
            }

            var instance = Activator.CreateInstance(instanceType) as ATutorialController;
            return instance;
        }
    }

    [Serializable]
    public class LevelInGameTutorialData : ATutorialData
    {
        [SerializeField] private int    _level;
        [SerializeField] private string _tutorialKey;

        public override bool IsShowTutorial() { return false; }

        public override bool IsTutorialCompleted()
        {
            int value = PlayerPrefs.GetInt($"Tutorial_{_tutorialKey}", 0);
            return value == 1;
        }

        public override void MarkTutorialCompleted()
        {
            PlayerPrefs.SetInt($"Tutorial_{_tutorialKey}", 1);
            PlayerPrefs.Save();
        }
    }

    public class TutorialManager : SingletonDontDestroy<TutorialManager>
    {
        [SerializeField] private LevelInGameTutorialData[] _levelInGameTutorialData;

        private ATutorialController _controllerInstance;
        private ATutorialData       _currentTutorialData;
        private Camera              _mainCamera;

        public bool   IsTutorialActive => _controllerInstance?.IsTutorialActive ?? false;
        public bool   IsTutorialPaused => _controllerInstance?.IsPaused ?? false;

        protected override void Awake()
        {
            base.Awake();
            SubscribeToEvents();
        }

        protected override void OnDestroy() { UnsubscribeFromEvents(); }

        private void SubscribeToEvents()
        {
            ATutorialController.OnTutorialStarted     += OnTutorialStarted;
            ATutorialController.OnTutorialCompleted   += OnTutorialCompleted;
            ATutorialController.OnTutorialSkipped     += OnTutorialSkipped;
            ATutorialController.OnTutorialPaused      += OnTutorialPaused;
            ATutorialController.OnTutorialResumed     += OnTutorialResumed;
            ATutorialController.OnTutorialStepChanged += OnTutorialStepChanged;
            ATutorialController.OnTutorialError       += OnTutorialError;
        }

        private void UnsubscribeFromEvents()
        {
            ATutorialController.OnTutorialStarted     -= OnTutorialStarted;
            ATutorialController.OnTutorialCompleted   -= OnTutorialCompleted;
            ATutorialController.OnTutorialSkipped     -= OnTutorialSkipped;
            ATutorialController.OnTutorialPaused      -= OnTutorialPaused;
            ATutorialController.OnTutorialResumed     -= OnTutorialResumed;
            ATutorialController.OnTutorialStepChanged -= OnTutorialStepChanged;
            ATutorialController.OnTutorialError       -= OnTutorialError;
        }

        public void OnLevelStart()
        {
            foreach (var tutInGame in _levelInGameTutorialData)
            {
                if (tutInGame.IsShowTutorial())
                {
                    ShowTutorial(tutInGame);
                    return;
                }
            }
        }

        public void SkipCurrentTutorial() { _controllerInstance?.SkipTutorial(); }

        public void PauseCurrentTutorial() { _controllerInstance?.PauseTutorial(); }

        public void ResumeCurrentTutorial() { _controllerInstance?.ResumeTutorial(); }

        public void StopCurrentTutorial() { _controllerInstance?.StopTutorial(); }

        private void ShowTutorial(ATutorialData tutorialData)
        {
            try
            {
                _currentTutorialData = tutorialData;
                _controllerInstance  = tutorialData.GetController();
                _controllerInstance.StartTutorial();
            }
            catch (Exception)
            {
                _currentTutorialData = null;
            }
        }

        private void OnTutorialStarted() { }

        private void OnTutorialCompleted()
        {
            if (_currentTutorialData != null)
            {
                _currentTutorialData.MarkTutorialCompleted();
                _currentTutorialData = null;
            }
        }

        private void OnTutorialSkipped() { _currentTutorialData = null; }

        private void OnTutorialPaused() { }

        private void OnTutorialResumed() { }

        private void OnTutorialStepChanged(int stepIndex) { }

        private void OnTutorialError(string errorMessage) { }
    }
}