namespace Game.Tutorial
{
    using UnityEngine;

    public class TutorialStep : MonoBehaviour
    {
        protected ATutorialController _controller;
        protected bool _isActive;
        
        public bool IsActive => _isActive;
        
        public virtual void Init(ATutorialController controller)
        {
            _controller = controller;
        }
        
        public virtual void StartStep()
        {
            _isActive = true;
        }

        public virtual void StopStep()
        {
            _isActive = false;
        }

        public virtual void DisposeStep()
        {
            _isActive = false;
            _controller = null;
        }
        
        protected void GoToNextStep()
        {
            if (_controller != null)
            {
                _controller.NextStep();
            }
        }
        
        protected void CompleteTutorial()
        {
            if (_controller != null)
            {
                _controller.StopTutorial();
            }
        }
        
        protected void SkipTutorial()
        {
            if (_controller != null)
            {
                _controller.SkipTutorial();
            }
        }
        
        protected void PauseTutorial()
        {
            if (_controller != null)
            {
                _controller.PauseTutorial();
            }
        }
        
        protected void ResumeTutorial()
        {
            if (_controller != null)
            {
                _controller.ResumeTutorial();
            }
        }
    }
}