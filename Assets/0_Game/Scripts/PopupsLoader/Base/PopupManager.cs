using Falcon.Helpers.Singleton;

namespace _1_An_Assets.Script.Utilities.Popup
{
    public class PopupManager : SingletonDontDestroy<PopupManager>
    {
        protected override void Awake()
        {
            base.Awake();
            RegisterToShowPopup();
        }

        protected override void OnDestroy()
        {
            UnregisterFromShowPopup();
            base.OnDestroy();
        }


        protected virtual void RegisterToShowPopup()
        {
            
        }

        protected virtual void UnregisterFromShowPopup()
        {
            
        }
    }
}
