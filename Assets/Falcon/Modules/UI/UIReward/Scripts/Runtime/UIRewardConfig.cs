using System.Collections.Generic;
 
using UnityEngine;

namespace Falcon.Modules.UI.Reward.Runtime
{
    public class UIRewardConfig : ScriptableObject
    {
        public float delayNextEntryList = 0.5f;
        public float delayNextEntrySpawn = 0.5f;
        public float delayNextEntryChest = 0.5f;

        public float entryListDelayAcceptFirstContinue = 0.275f;
        public float entryListDurationTweenFadeBackground = 0.25f;
        public float entryListDurationTweenScaleTitle = 0.25f;
        public float entryListDurationTweenScaleDescription = 0.325f;
        public float entryListDurationTweenScaleContinue = 0.325f;

        public float entryListDurationTweenScaleItem = 0.275f;
        public float entryListDelayPoolEachItem = 0.05f;

        public float entryChestHeightJump = 5f;
        public float entryChestTweenScale = 1f;
        public float entryChestDurationJump = 1f;
        public float entryChestDurationTweenScale = 0.275f;
        public float entryChestDurationMoveItem = 0.5f;
        public float entryChestDurationTweenScaleItem = 0.275f;
        public float entryChestDelayPoolEachItem = 0.05f;

        public Vector2 entrySpawnPositionRangeX = new Vector2(-125, 125);
        public Vector2 entrySpawnPositionRangeY = new Vector2(-50, 100);
        public float entrySpawnDurationTweenScaleItem = 0.275f;
        public float entrySpawnValueRelativeMoveYItem = 5f;
        public float entrySpawnDurationTweenMoveYItem = 0.275f;
        public float entrySpawnDelayTweenMoveYItem = 0.275f;
        public float entrySpawnDelayPoolEachItem = 0.05f;
    }
}
