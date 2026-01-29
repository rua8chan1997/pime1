namespace Game.Gameplay.GrillBoard.Mechanic
{
    using Game.Events;
    using Game.Scripts.Level;

    public class UnlockGrillMechanic : AConditionalGrillMechanic<UnlockGrillView>
    {
        private readonly int _unlockItemId;

        public UnlockGrillMechanic(GrillData data) : base(
            data, 
            data.mechanicData.requirement / 1000)
        {
            _unlockItemId = data.mechanicData.requirement % 1000;
        }

        protected override string ViewResourcePath => "GrillBoards/UnlockGrill";

        protected override void OnViewInitialize(UnlockGrillView view)
        {
            view.Init(_data.mechanicData.requirement);
        }

        protected override bool ShouldProcessMatch(ItemMatchedSignal signal)
        {
            return signal.ItemId == _unlockItemId;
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
    }
}
