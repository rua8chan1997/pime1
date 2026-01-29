namespace Game.Gameplay.Item
{
    using Game.Gameplay.Utilities;
    using UnityEngine;

    public interface IItemContainer
    {
         bool      ReceiveItem(ABaseItemController item, MoveData data = default);
         bool      ReceiveItem(Vector3 targetPosition, ABaseItemController item, MoveData data = default);
         bool      ReleaseItem(ABaseItemController item);
         bool      ReleaseItemFromLayer(ABaseItemController item, int layer);
         bool      HasAvailableSlot { get; }
         bool      IsInteractable   { get; }
         void      CheckToCollectItem();
         Transform Trans { get; }
    }

    public interface IGrillAdapter
    {
         IItemContainer Container { get; set; }
    }
}