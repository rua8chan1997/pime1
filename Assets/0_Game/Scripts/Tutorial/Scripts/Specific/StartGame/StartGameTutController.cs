namespace Game.Tutorial
{
    using Game.Gameplay.Manager;

    public class StartGameTutController : ATutorialController
    {
        protected override string TutPrefabPath => "StartGameTutorial";

        public override void StartTutorial()
        {
            base.StartTutorial();
            InteractionBlocker.Instance.BlockAllInteractions();
        }

        public override void StopTutorial()
        {
            base.StopTutorial();
            InteractionBlocker.Instance.UnblockAllInteractions();
        }
    }
}