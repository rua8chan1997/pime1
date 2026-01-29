using System.Collections.Generic;
using UnityEngine;

namespace Game.Events
{
    public struct StartLevelSignal
    {
        public int  levelIndex;
        public bool useHammer;
        public bool useWand;
    }
    
    public struct WinGameSignal
    {
        
    }

    public struct LoseGameSignal
    {
        public string loseReason;
    }

    public struct ContinueGameSignal
    {
        public List<string> loseReasons; 
    }

    public struct PlayerDragSignal
    {
        
    }

    public struct ItemMatchedSignal
    {
        public int ItemId;
        public Vector3 Position;
        public bool RequireMatched;
    }

    public struct ItemPlacedSignal
    {
        public int ItemId;
    }

    public struct UseBoosterSignal
    {
        public int  boosterIndex;
        public bool isFromRewardVideo;
        public bool isAfterFailed;
    }

    public struct CompleteUseBoosterSignal
    {
        public int  boosterIndex;
        public bool isUseSuccess;
    }

    public struct FocusGrillOnTutorialSignal
    {
        public int fromGrillIndex;
        public int toGrillIndex;
        public int fromSlotIndex;
    }

    public struct UnFocusGrillOnTutorialSignal
    {
        
    }

    public struct FocusFoodBoxOnTutorialSignal
    {
        public int foodBoxIndex;
    }

    public struct UnFocusFoodBoxOnTutorialSignal
    {
        
    }

    public struct ItemPlacedInLayeredGrillSignal
    {
        
    }

    public struct Match3CollectedSignal
    {
        public int ItemId;
        public List<Gameplay.Item.ABaseItemController> Items;
    }

    public struct GrillBoardClickedSignal
    {
        public Gameplay.Item.IItemContainer Container;
        public UnityEngine.EventSystems.PointerEventData EventData;
    }

    public struct OnLevelLoadedCompleteSignal
    {
        
    }

    public struct StarCollectedSignal
    {
        public int amount;
    }
}