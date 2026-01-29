using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class PageManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    private PageBase _prePage;
    private PageBase _currentPage;
    private int      _currentPageIndex;

    private List<PageBase> Pages { get; set; }
    private bool           _isInit = false;

    public void Initialize(int startIndex)
    {
        Init();

        Pages[startIndex].WakeUp();
        if (startIndex >= 0 && startIndex < Pages.Count)
        {
            _currentPage      = Pages[startIndex];
            _currentPageIndex = startIndex;
            _currentPage.OnSelect();
        }
    }

    private void Init()
    {
        if (_isInit) return;
        _isInit = true;
        Pages   = gameObject.GetComponentsInChildren<PageBase>(true).ToList();

        foreach (var t in Pages)
        {
            t.Sleep();
        }
    }

    private Sequence _swapSeq;
    public void TransitionToPage(int pageIndex)
    {
        if (_currentPageIndex == pageIndex || pageIndex < 0 || pageIndex >= Pages.Count) return;

        int prePageIndex = _currentPageIndex;
        _prePage = _currentPage;

        _currentPageIndex = pageIndex;
        _currentPage      = Pages[_currentPageIndex];

        _prePage?.OnDeselect();
        _currentPage.OnSelect();

        _swapSeq?.Kill();
        _swapSeq = DOTween.Sequence();
        if (canvasGroup != null) canvasGroup.interactable = false;

        _swapSeq = DOTween.Sequence();
        if (canvasGroup != null) canvasGroup.interactable = false;

        var factor                   = prePageIndex < _currentPageIndex ? -1 : 1;
        var newPageAnchoredStartPosX = _currentPage.RectTransform.rect.width * (-factor);

        if (_prePage)
        {
            var prePageAnchoredDesPosX = _prePage.RectTransform.rect.width * factor;
            _swapSeq.Insert(0, _prePage.RectTransform.DOAnchorPosX(prePageAnchoredDesPosX, 0.25f).SetEase(Ease.InOutSine));
        }

        _currentPage.WakeUp();
        _currentPage.RectTransform.anchoredPosition = new Vector2(newPageAnchoredStartPosX, 0);
        _swapSeq
            .Insert(0, _currentPage.RectTransform.DOAnchorPosX(0, 0.25f).SetEase(Ease.InOutSine))
            .OnComplete(() =>
            {
                _prePage?.Sleep();
                if (canvasGroup != null) canvasGroup.interactable = true;
            });
    }

    public int FindPageIndex<T>() where T : PageBase
    {
        if (Pages == null || Pages.Count == 0)
        {
            Init();
        }

        if (Pages is null)
        {
        }

        for (var i = 0; i < Pages.Count; i++)
        {
            if (Pages[i] is T) return i;
        }

        return -1;
    }

    public void RefreshCurrentPage()
    {
        if (_currentPage != null)
        {
            _currentPage.OnSelect();
        }
    }

    // public void InitPages(int startPage)
    // {
    //     Pages = gameObject.GetComponentsInChildren<PageBase>(true).ToList();
    //
    //     for (int i = 0; i < Pages.Count; i++)
    //     {
    //         if (i != startPage) Pages[i].Sleep();
    //     }
    // }
    // public void GoToPanel(int prePageIndex, int newPageIndex)
    // {
    //     _swapSeq?.Kill();
    //     if (prePageIndex == newPageIndex)
    //     {
    //         if (_prePage != null && _prePage != Pages[newPageIndex]) _prePage.Sleep();
    //         _currentPage = Pages[newPageIndex];
    //         Pages[newPageIndex].WakeUp();
    //         Pages[newPageIndex].RectTransform.anchoredPosition = Vector2.zero;
    //     }
    //     else
    //     {
    //         ////Show anim of hole
    //         //if (Pages[newPageIndex] is HomePage)
    //         //{
    //         //    MenuUI.Instance.HoleLevelUI.PlayRaconAnim("appear", true);
    //         //}
    //
    //         _swapSeq = DOTween.Sequence();
    //         if (canvasGroup != null) canvasGroup.interactable = false;
    //         if (_prePage != null) _prePage.Sleep();
    //         _prePage     = _currentPage;
    //         _currentPage = Pages[newPageIndex];
    //
    //         int factor                   = prePageIndex < newPageIndex ? -1 : 1;
    //         var prePageAnchoredDesPosX   = _prePage.RectTransform.rect.width * factor;
    //         var newPageAnchoredStartPosX = _currentPage.RectTransform.rect.width * (-factor);
    //
    //         if (_prePage)
    //             _swapSeq.Insert(0, _prePage.RectTransform.DOAnchorPosX(prePageAnchoredDesPosX, 0.25f).SetEase(Ease.InOutSine));
    //
    //         _currentPage.WakeUp();
    //         _currentPage.RectTransform.anchoredPosition = new Vector2(newPageAnchoredStartPosX, 0);
    //         _swapSeq
    //             .Insert(0, _currentPage.RectTransform.DOAnchorPosX(0, 0.25f).SetEase(Ease.InOutSine))
    //             .OnComplete(() =>
    //             {
    //                 _prePage.Sleep();
    //                 if (canvasGroup != null) canvasGroup.interactable = true;
    //             });
    //     }
    // }

    /*private Vector2 touchStartPos;    // Vị trí bắt đầu của ngón tay
    private Vector2 touchEndPos;      // Vị trí kết thúc của ngón tay
    public float minSwipeDistance = 75f; // Khoảng cách tối thiểu để được tính là vuốt
    public static bool LockSwipe = false;
    void Update()
    {
        if (CoverLoadingPopup.IsShowing == false && SceneController.Instance.PopupShowing == 0 && LockActionManager.Instance.LockCount == 0 && SpamPopupController.IsSpammingPopup == false && LockSwipe == false)
            DetectSwipe();
        else
        {
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                touchStartPos = touch.position;
            }
        }
    }
    void DetectSwipe()
    {
        // Kiểm tra trên thiết bị cảm ứng
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    touchStartPos = touch.position;
                    break;

                case TouchPhase.Ended:
                    touchEndPos = touch.position;
                    CheckSwipeDirection();
                    break;
            }
        }

        // Kiểm tra trên chuột (dành cho PC)
        if (Input.GetMouseButtonDown(0))
        {
            touchStartPos = Input.mousePosition;
        }
        if (Input.GetMouseButtonUp(0))
        {
            touchEndPos = Input.mousePosition;
            CheckSwipeDirection();
        }
    }

    void CheckSwipeDirection()
    {
        float swipeDistance = Vector2.Distance(touchStartPos, touchEndPos);

        // Đảm bảo khoảng cách vuốt đủ lớn để tính là vuốt
        if (swipeDistance >= minSwipeDistance)
        {
            Vector2 swipeVector = touchEndPos - touchStartPos;

            // Kiểm tra xem vuốt ngang hay dọc
            if (Mathf.Abs(swipeVector.x) > Mathf.Abs(swipeVector.y))
            {
                // Vuốt ngang
                if (swipeVector.x > 0)
                {
                    Debug.Log("Vuốt sang phải");
                    int currentPageIndex = Nav.CurrentPanel.PageIndex;
                    if (currentPageIndex > 0)
                    {
                        Nav.OnSelectPanel(currentPageIndex - 1);
                    }
                }
                else
                {
                    Debug.Log("Vuốt sang trái");
                    int currentPageIndex = Nav.CurrentPanel.PageIndex;
                    if (currentPageIndex < Pages.Count - 1)
                    {
                        Nav.OnSelectPanel(currentPageIndex + 1);
                    }
                }
            }
            else
            {
                // Vuốt dọc (tùy chọn nếu bạn muốn mở rộng)
                if (swipeVector.y > 0)
                {
                    Debug.Log("Vuốt lên trên");
                }
                else
                {
                    Debug.Log("Vuốt xuống dưới");
                }
            }
        }
    }

    public void ClearTouch()
    {
        touchStartPos = Vector2.zero;
        touchEndPos = Vector2.zero;
    }*/
    // public void OnSelectShop()
    // {
    //     if (Pages == null) return; 
    //
    //     for (int i = 0; i < Pages.Count; i++)
    //     {
    //         if (Pages[i] is ShopPage)
    //         {
    //             Nav.OnSelectPanel(i);
    //             return;
    //         }
    //     }
    // }
    // public void OnSelectHome()
    // {
    //     if (Pages == null) return;
    //
    //     for (int i = 0; i < Pages.Count; i++)
    //     {
    //         if (Pages[i] is HomePage)
    //         { 
    //             Nav.OnSelectPanel(i);
    //             return;
    //         }
    //     }
    // }
}