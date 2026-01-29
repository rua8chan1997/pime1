using UnityEngine;

public class SingletonDontDestroy<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;

    public static T Instance;

    public static bool IsNull => _instance == null;

    protected bool IsInstance => _instance == this;

    protected virtual bool OverrideOldInstance => false;
    
    protected virtual void Awake()
    {
        if (_instance == null)
        {
            _instance = this as T;
        }
        else if (_instance != this)
        {
            if (!OverrideOldInstance)
            {
                Destroy(gameObject);
                return;
            }
            else
            {
                Destroy(_instance.gameObject);
                _instance = this as T;
            }
        }

        if (_instance == this)
        {
            var go = gameObject;
            Debug.Log($"Make {go.name} ({typeof(T)}) dont destroy!", go);
            transform.SetParent(null);
            DontDestroyOnLoad(go);
        }
    }

    protected virtual void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
            Debug.Log($"Destroy old singleton dont destroy instance : {name}!");
        }
        else
        {
            if (!OverrideOldInstance) 
                Debug.Log($"Destroy duplicated singleton dont destroy: {name}!");
        }
    }
}
