namespace Game.Gameplay.Base
{
    using UnityEngine;
    using UnityEngine.EventSystems;

    public interface IItemSelected
    {
        void ItemSelected(PointerEventData eventData);
    }

    public interface IItemDeselected
    {
           void ItemDeselected(PointerEventData eventData);
    }

    public interface IUpdate
    {
           void OnUpdate(float deltaTime);
    }
    
    public interface ITrigger2D
    {
           void OnTriggerEnter2D(Collider2D other);
           void OnTriggerExit2D(Collider2D other);
    }

     public interface IItemBeginDrag
    {
         void OnBeginDrag(PointerEventData eventData);
    }

    public interface IItemDrag
    {
         void OnDrag(PointerEventData eventData);
    }

    public interface IItemEndDrag
    {
         void OnEndDrag(PointerEventData eventData);
    }
}