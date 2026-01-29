namespace Game.Gameplay.Booster
{
    using System.Linq;
    using Game.Gameplay.Collecting;
    using Game.Gameplay.WaitingQueue;
    using Game.Manager;

    public class FridgeBooster : ABaseInGameBooster
    {
        private            WaitingSlotsManager _waitingSlotsManager;
        protected override int BoosterIndex => 3;

        public FridgeBooster(GameAlgorithm gameAlgorithm, LogicBoardManager logicManager) : base(gameAlgorithm, logicManager)
        {
            _waitingSlotsManager = logicManager.WaitingQueueManager as WaitingSlotsManager;
        }
        
        public override void ApplyBooster()
        {
            if (_logicManager.WaitingQueueManager is WaitingSlotsManager waitingSlotsManager)
            {
                bool success = waitingSlotsManager.StoreAllDishesInFridge();
                if (success)
                {
                    EmitSuccess();
                }
                else
                {
                    EmitFailure();
                }
            }
            else
            {
                EmitFailure();
            }
        }
        
        public override bool CanUseBooster()
        {
            return (_logicManager.WaitingQueueManager as WaitingSlotsManager)?.CurrentSlot<WaitingSlot>().Any(x => x.CurrentFoodBox.Id != -1) ?? false;
        }
        
        public override void ActiveBooster()   { }
        public override void DeActiveBooster() { }
        public override void ReleaseBooster()  { }

        
    }
}