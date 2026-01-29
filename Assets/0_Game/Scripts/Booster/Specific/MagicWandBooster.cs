namespace Game.Gameplay.Booster
{
    using System.Linq;
    using Game.Gameplay.Collecting;
    using Game.Gameplay.RequirementQueue;
    using Game.Manager;
    using Game.Manager.ItemStorage;
    using UnityEngine;

    public class MagicWandBooster : ABasePreBooster
    {
        protected override int BoosterIndex => 4;

        public MagicWandBooster(GameAlgorithm gameAlgorithm, LogicBoardManager logicManager) : base(gameAlgorithm, logicManager)
        {
        }

        public override void ApplyBooster()
        {
        }


        public override void ActiveBooster() { }

        public override void DeActiveBooster() { }

        public override void ReleaseBooster() { }
    }
}

