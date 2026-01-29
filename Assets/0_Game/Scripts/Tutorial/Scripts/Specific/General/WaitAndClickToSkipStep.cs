namespace Game.Tutorial
{
    using UnityEngine;
    using UnityEngine.UI;

    public class WaitAndClickToSkipStep : WaitToNextStep
    {
        [SerializeField] private Button _skipButton;

        public override void StartStep()
        {
            base.StartStep();
            _skipButton.onClick.AddListener(ClickToStopStep);
        }

        public override void StopStep()
        {
            base.StopStep();
            _skipButton.onClick.RemoveListener(ClickToStopStep);
        }

        private void ClickToStopStep()
        {
            GoToNextStep();
        }
    }
}