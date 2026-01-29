namespace Game.Manager
{
    using System.Collections;
    using Falcon.Helpers.Singleton;
    using UnityEngine;

    public class OutGameManager : Singleton<OutGameManager>
    {
        [Header("UI Components")] [SerializeField]
        private Navigator _navigator;

        [SerializeField] private PageManager _pageManager;

        [Header("Options")] [SerializeField] private int _startPageIndex;

        protected override void Awake()
        {
            base.Awake();
            if (_navigator != null)
            {
                _navigator.OnTabSelected += HandleTabSelection;
            }

            if (_pageManager != null)
            {
                _pageManager.Initialize(_startPageIndex);
            }

            HandleTabSelection(_startPageIndex);
        }

        private void Start() { StartCoroutine(WaitToLoginSuccess()); }

        private void OnEnable()
        {
            GotoHomePage();
        }

        protected override void OnDestroy()
        {
            if (_navigator != null)
            {
                _navigator.OnTabSelected -= HandleTabSelection;
            }
            base.OnDestroy();
        }

        private void HandleTabSelection(int index)
        {
            _pageManager.TransitionToPage(index);

            _navigator.UpdateTabVisuals(index);
        }

        IEnumerator WaitToLoginSuccess() { yield return null; }

        public void GotoShopPage()
        {
            int shopIndex = _pageManager.FindPageIndex<ShopPage>();
            if (shopIndex != -1)
            {
                HandleTabSelection(shopIndex);
            }
        }

        public void GotoHomePage()
        {
            int homeIndex = _pageManager.FindPageIndex<HomePage>();
            if (homeIndex != -1)
            {
                HandleTabSelection(homeIndex);
                _pageManager.RefreshCurrentPage();
            }
        }
        
        public void HandleBannerAdsShow(bool isBannerShow)
        {
            if (_navigator != null)
            {
                _navigator.OnBannerAdsShow(isBannerShow);
            }
        }

    }
}