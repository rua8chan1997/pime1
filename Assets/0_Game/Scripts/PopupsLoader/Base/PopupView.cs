namespace _1_An_Assets.Script.Utilities.Popup
{
    public abstract class PopupView<TModel> : InGamePopupBase where TModel : class
    {
        protected TModel Model { get; private set; }

        public sealed override void OnShow()
        {
            base.OnShow();
        }

        public virtual void OnShow(TModel model)
        {
            if (model == null)
            {
                UnityEngine.Debug.LogError($"Cannot show popup {this.GetType().Name} with a null model.");
                return;
            }
            
            Model = model;
            this.OnShow();
        }

        public override void OnClose()
        {
            base.OnClose();
            Model = null;
        }
    }
}
