namespace Game.Gameplay.GrillBoard.Mechanic
{
    using Game.Events;
    using Game.Scripts.Level;

    public class CountDownGrillMechanic : AConditionalGrillMechanic<CountdownGrillBoardView>
    {
        public CountDownGrillMechanic(GrillData data) : base(
            data, 
            data.mechanicData.requirement)
        {
        }

        protected override string ViewResourcePath => "GrillBoards/CountdownGrill";

        protected override void OnViewInitialize(CountdownGrillBoardView view)
        {
            view.Init(_remainingMatches);
        }

        protected override bool ShouldProcessMatch(ItemMatchedSignal signal)
        {
            return true;
        }

        protected override void OnMatchProcessed(int remainingMatches)
        {
            _view?.OnProcess(remainingMatches);
        }

        protected override void OnUnlockComplete()
        {
            _view?.Show();
            base.OnUnlockComplete();
        }

        protected override bool CanReleaseWhenInitializing => true;
    }
}
