using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _1_An_Assets.Script.Utilities.Popup
{
    public enum PopupBaseShowingStatus
    {
        None,
        Showing,
        Closing,
    }

    public abstract class PopupBase : MonoBehaviour
    {
        private static int  sortingOrder;
        public static  bool IsShowingPopup;

        public Action                 onShowedAction;
        public Action                 onCloseAction;
        public PopupBaseShowingStatus PopupStatus { get; set; } = PopupBaseShowingStatus.None;

        public Action onShowCompleteAction;

        [SerializeField] protected Canvas canvas;

        public virtual int EffectSortingOrders() { return 0; }

        protected virtual RenderMode RenderMode() { return UnityEngine.RenderMode.ScreenSpaceCamera; }

        protected virtual string LayerName() { return "MainUI"; }

        protected virtual bool ClearActionAfterInvoke() { return true; }


        public virtual void OnShow()
        {
            if (PopupStatus == PopupBaseShowingStatus.Showing)
                return;
            PopupStatus    = PopupBaseShowingStatus.Showing;
            IsShowingPopup = true;
            sortingOrder++;
            PopupsLoader.PopupShowing++;
            if (!canvas) canvas = GetComponent<Canvas>();
            if (canvas)
            {
                canvas.renderMode       = RenderMode();
                canvas.worldCamera      = Camera.allCameras.FirstOrDefault(cam => cam.CompareTag("UICamera"));
                canvas.sortingLayerName = LayerName();
                canvas.sortingOrder     = sortingOrder;
            }

            gameObject.SetActive(true);
            EventSystem.current.SetSelectedGameObject(null);

            onShowedAction?.Invoke();
            if (ClearActionAfterInvoke())
            {
                onShowedAction = null;
            }

            sortingOrder += EffectSortingOrders();
        }

        public virtual void OnShow(Action newOnCloseAction)
        {
            onCloseAction = newOnCloseAction;
            OnShow();
        }

        public virtual void OnClose()
        {
            if (PopupStatus == PopupBaseShowingStatus.Closing)
                return;
            PopupStatus    = PopupBaseShowingStatus.Closing;
            IsShowingPopup = false;
            PopupsLoader.PopupShowing--;
            gameObject.SetActive(false);
            onCloseAction?.Invoke();
            if (ClearActionAfterInvoke())
            {
                onCloseAction = null;
            }
        }

#if UNITY_EDITOR
        [Header("Popup Editor")] [SerializeField]
        protected bool editorInitFields;

        protected virtual void OnValidate()
        {
            if (editorInitFields)
            {
                editorInitFields = false;
                if (canvas == null) canvas = GetComponent<Canvas>();
                if (canvas != null)
                {
                    canvas.renderMode       = RenderMode();
                    canvas.worldCamera      = Camera.main;
                    canvas.sortingLayerName = LayerName();
                }
            }
        }
#endif
    }
}