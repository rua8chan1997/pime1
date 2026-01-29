namespace Game.Tutorial
{
    using System.Collections.Generic;
    using UnityEngine;
    using System;
    using System.Linq;

    public abstract class ATutorialController
    {
        protected readonly List<TutorialStep> _tutorialSteps = new List<TutorialStep>();

        protected GameObject   _tutPrefab;
        protected GameObject   _tutInstance;
        protected int          _currentStepIndex;
        protected TutorialStep _currentStep;
        protected bool         _isPaused;
        protected bool         _isTutorialActive;

        public static event Action         OnTutorialStarted;
        public static event Action         OnTutorialCompleted;
        public static event Action         OnTutorialSkipped;
        public static event Action         OnTutorialPaused;
        public static event Action         OnTutorialResumed;
        public static event Action<int>    OnTutorialStepChanged;
        public static event Action<string> OnTutorialError;

        public bool         IsTutorialActive => _isTutorialActive;
        public bool         IsPaused         => _isPaused;
        public int          CurrentStepIndex => _currentStepIndex;
        public int          TotalSteps       => _tutorialSteps?.Count ?? 0;
        public TutorialStep CurrentStep      => _currentStep;

        protected abstract string TutPrefabPath { get; }

        public virtual void StartTutorial()
        {
            _tutPrefab = LoadTutorialPrefab();
            if (_tutPrefab == null)
            {
                OnTutorialError?.Invoke($"Failed to load tutorial prefab: {TutPrefabPath}");
                return;
            }

            _tutInstance = GameManagerLucNN.ins.Rent(_tutPrefab, TutorialManager.Instance.transform);
            if (_tutInstance == null)
            {
                OnTutorialError?.Invoke("Failed to instantiate tutorial prefab");
                return;
            }

            var canvas                             = _tutInstance.GetComponent<Canvas>();
            if (canvas != null) canvas.worldCamera = Camera.allCameras.FirstOrDefault(x => x.tag.Equals("UICamera"));

            _tutorialSteps.Clear();
            _tutorialSteps.AddRange(_tutInstance.GetComponentsInChildren<TutorialStep>());

            if (_tutorialSteps.Count == 0)
            {
                OnTutorialError?.Invoke("No Tutorial steps found");
                StopTutorial();
                return;
            }

            foreach (var step in _tutorialSteps)
            {
                step.gameObject.SetActive(false);
                step.Init(this);
            }

            _currentStepIndex = 0;
            _currentStep      = _tutorialSteps[0];
            _currentStep.gameObject.SetActive(true);
            _currentStep.StartStep();
            _isTutorialActive = true;
            _isPaused         = false;

            OnTutorialStart();
            OnTutorialStarted?.Invoke();
            OnTutorialStepChanged?.Invoke(_currentStepIndex);
        }

        public virtual void NextStep()
        {
            if (!_isTutorialActive || _isPaused) return;

            if (_currentStep != null)
            {
                _currentStep.StopStep();
                _currentStep.gameObject.SetActive(false);
            }

            _currentStepIndex++;

            if (_currentStepIndex >= _tutorialSteps.Count)
            {
                StopTutorial();
                return;
            }

            _currentStep = _tutorialSteps[_currentStepIndex];
            _currentStep.gameObject.SetActive(true);
            _currentStep.StartStep();

            OnTutorialNextStep();
            OnTutorialStepChanged?.Invoke(_currentStepIndex);
        }

        public virtual void StopTutorial()
        {
            _isTutorialActive = false;
            _isPaused         = false;

            foreach (var step in _tutorialSteps)
            {
                step?.DisposeStep();
            }

            OnTutorialStop();
            OnTutorialCompleted?.Invoke();

            if (_tutInstance != null)
            {
                GameManagerLucNN.ins.Return(_tutInstance);
                _tutInstance = null;
            }

            _tutorialSteps.Clear();
            _currentStep      = null;
            _currentStepIndex = 0;
        }

        public virtual void SkipTutorial()
        {
            if (!_isTutorialActive) return;

            OnTutorialSkipped?.Invoke();
            StopTutorial();
        }

        public virtual void PauseTutorial()
        {
            if (!_isTutorialActive || _isPaused) return;

            _isPaused = true;
            _currentStep?.StopStep();
            OnTutorialPaused?.Invoke();
        }

        public virtual void ResumeTutorial()
        {
            if (!_isTutorialActive || !_isPaused) return;

            _isPaused = false;
            _currentStep?.StartStep();
            OnTutorialResumed?.Invoke();
        }

        protected virtual void OnTutorialStart()    { }
        protected virtual void OnTutorialNextStep() { }
        protected virtual void OnTutorialStop()     { }

        private GameObject LoadTutorialPrefab() { return (GameObject)Resources.Load(TutPrefabPath); }
    }
}