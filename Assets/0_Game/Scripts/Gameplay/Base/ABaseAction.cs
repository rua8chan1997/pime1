using UnityEngine.EventSystems;

namespace Game.Gameplay.Base
{
    public abstract class ABaseAction
    {
        private readonly ABaseController _controller;

        protected T GetController<T>() where T : ABaseController => _controller as T;

        public ABaseAction(ABaseController controller)
        {
            _controller = controller;
        }
        
        public virtual void StartAction()
        {
               
        }

        public virtual void StopAction()
        {
            
        }
    }
}