namespace Game.Gameplay.Booster
{
    using Game.Manager;

    public abstract class ABaseBoosterController
    {
        protected GameAlgorithm _gameAlgorithm;
        protected LogicBoardManager _logicManager;
        
        public ABaseBoosterController(GameAlgorithm gameAlgorithm, LogicBoardManager logicManager)
        {
            _gameAlgorithm = gameAlgorithm;
            _logicManager = logicManager;
        }
        
        public abstract void ApplyBooster();
        public abstract void ActiveBooster();
        public abstract void DeActiveBooster();
        public abstract void ReleaseBooster();
        public abstract bool CanUseBooster();
    }
}