using UnityEngine;

public abstract class PageController<T> : MonoBehaviour, IPageController where T : PageBase
{
    [SerializeField] protected T _view;

    protected virtual void Awake()
    {
        _view ??= GetComponent<T>();
    }

    public void OnPageEnter()
    {
        InitialLoadData();
        RegisterViewEvents();
    }
    
    
    public void OnPageExit()
    {
        UnregisterViewEvents();
    }

    protected abstract void InitialLoadData();
    protected abstract void RegisterViewEvents();
    protected abstract void UnregisterViewEvents();
}