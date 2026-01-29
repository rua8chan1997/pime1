using UnityEngine;

public abstract class PageBase : MonoBehaviour
{
    [SerializeField] protected RectTransform rectTransform;

    private IPageController _pageController;
    
    public RectTransform RectTransform
    {
        get
        {
            if (!rectTransform)
            {
                rectTransform = GetComponent<RectTransform>();
            }

            return rectTransform;
        }
    }

    protected virtual void Awake()
    {
        _pageController ??= GetComponent<IPageController>();
        if (_pageController == null)
        {
            Debug.LogWarning("Page Controller not found");
        }
    }

    public virtual void OnSelect()
    {
        _pageController?.OnPageEnter();
    }
    public virtual void OnDeselect()
    {
        _pageController?.OnPageExit();
    }

    public virtual void Sleep()
    {
        gameObject.SetActive(false);
    }

    public virtual void WakeUp()
    {
        gameObject.SetActive(true);
    }
}
