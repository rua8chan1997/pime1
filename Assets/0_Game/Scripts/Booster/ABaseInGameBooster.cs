namespace Game.Gameplay.Booster
{
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Manager;

    public abstract class ABaseInGameBooster : ABaseBoosterController
    {
        protected abstract int BoosterIndex { get; }

        protected ABaseInGameBooster(GameAlgorithm gameAlgorithm, LogicBoardManager logicManager) : base(gameAlgorithm, logicManager)
        {
        }

        protected void EmitSuccess()
        {
            GameEvent<CompleteUseBoosterSignal>.Emit(GameEventConst.COMPLETE_USE_BOOSTER, new CompleteUseBoosterSignal()
            {
                boosterIndex = BoosterIndex,
                isUseSuccess = true,
            });
        }

        protected void EmitFailure()
        {
            GameEvent<CompleteUseBoosterSignal>.Emit(GameEventConst.COMPLETE_USE_BOOSTER, new CompleteUseBoosterSignal()
            {
                boosterIndex = BoosterIndex,
                isUseSuccess = false,
            });
        }

        public override bool CanUseBooster()
        {
            return true;
        }
    }
}