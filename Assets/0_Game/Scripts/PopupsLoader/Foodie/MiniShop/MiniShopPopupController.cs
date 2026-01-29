namespace Game.Popup.MiniShop
{
    using _1_An_Assets.Script.Utilities.Popup;

    public static class MiniShopPopupController
    {
        private const string MiniShopPopupPath = "MiniShop";
        private static MiniShopPopup miniShopPopup;
        private static MiniShopModel model;

        public static void ShowPopup(MiniShopPopupSignal signal)
        {
            model = new MiniShopModel();

            miniShopPopup = PopupsLoader.Instance.LoadPopup<MiniShopPopup>(MiniShopPopupPath);

            if (miniShopPopup != null)
            {
                miniShopPopup.OnClickClose -= OnClose;
                miniShopPopup.OnClickClose += OnClose;

                miniShopPopup.OnShow(model);
            }
        }

        private static void OnClose()
        {
            miniShopPopup?.OnClose();
        }
    }
}