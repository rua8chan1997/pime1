namespace Game.Gameplay.Base
{
    using UnityEngine.EventSystems;

    public class ABaseController
    {
        protected ABaseAction _action;

        
        protected virtual void OnItemSelected(PointerEventData eventData)
        {
            if (_action is IItemSelected itemSelected)
            {
                itemSelected.ItemSelected(eventData);
            }
        }

        protected virtual void OnItemDeselected(PointerEventData eventData)
        {
            if (_action is IItemDeselected itemDeselected)
            {
                itemDeselected.ItemDeselected(eventData);
            }
        }

        public void Update(float deltaTime)
        {
            if (_action is IUpdate updatable)
            {
                updatable.OnUpdate(deltaTime);
            }
        }

        public void ChangeAction(ABaseAction nextAction)
        {
            _action?.StopAction();
            _action = nextAction;
            _action?.StartAction();
        }
    }
}