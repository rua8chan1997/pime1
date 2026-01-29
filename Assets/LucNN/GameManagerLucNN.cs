using System.Collections.Generic;
using UnityEngine;

public class GameManagerLucNN : MonoBehaviour
{
    public static GameManagerLucNN ins;

    public AudioSource soundTap;
    public TextAsset levelAsset;
    public int maxAdsGrillInGame = 0;
    public int defaultShowedRequirementSlotCount = 5;
    public int defaultShowedSlotCount = 5;
    public bool isUseLevelTime = false;
    public int playTimes = 180;

    // GameObject Pool
    private Dictionary<GameObject, Queue<GameObject>> _poolDictionary = new Dictionary<GameObject, Queue<GameObject>>();
    private Dictionary<GameObject, GameObject> _activeObjects = new Dictionary<GameObject, GameObject>(); // Track active objects to their prefabs
    private Transform _poolRoot;

    private void Awake()
    {
        ins = this;
        _poolRoot = new GameObject("PoolRoot").transform;
        _poolRoot.SetParent(transform);
        _poolRoot.gameObject.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// Rent a GameObject from the pool. If none available, instantiate a new one.
    /// </summary>
    public GameObject Rent(GameObject prefab)
    {
        if (prefab == null) return null;

        if (!_poolDictionary.TryGetValue(prefab, out var queue))
        {
            queue = new Queue<GameObject>();
            _poolDictionary[prefab] = queue;
        }

        GameObject obj = null;
        while (queue.Count > 0)
        {
            obj = queue.Dequeue();
            if (obj != null)
            {
                break;
            }
        }

        if (obj == null)
        {
            obj = Instantiate(prefab);
            obj.name = prefab.name;
        }

        obj.SetActive(true);
        _activeObjects[obj] = prefab;
        return obj;
    }

    /// <summary>
    /// Rent a GameObject from the pool and set its parent.
    /// </summary>
    public GameObject Rent(GameObject prefab, Transform parent)
    {
        var obj = Rent(prefab);
        if (obj != null && parent != null)
        {
            obj.transform.SetParent(parent);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one;
        }
        return obj;
    }

    /// <summary>
    /// Rent a GameObject from the pool with position, rotation and parent.
    /// </summary>
    public GameObject Rent(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
    {
        var obj = Rent(prefab);
        if (obj != null)
        {
            if (parent != null)
            {
                obj.transform.SetParent(parent);
                obj.transform.localPosition = position;
                obj.transform.localRotation = rotation;
                obj.transform.localScale = Vector3.one;
            }
            else
            {
                obj.transform.position = position;
                obj.transform.rotation = rotation;
            }
        }
        return obj;
    }

    /// <summary>
    /// Return a GameObject to the pool.
    /// </summary>
    public void Return(GameObject obj)
    {
        if (obj == null) return;

        if (!_activeObjects.TryGetValue(obj, out var prefab))
        {
            Debug.LogWarning($"Trying to return object {obj.name} that was not rented from pool. Destroying instead.");
            Destroy(obj);
            return;
        }

        obj.SetActive(false);
        obj.transform.SetParent(_poolRoot);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;
        obj.transform.localScale = Vector3.one;

        if (!_poolDictionary.TryGetValue(prefab, out var queue))
        {
            queue = new Queue<GameObject>();
            _poolDictionary[prefab] = queue;
        }

        queue.Enqueue(obj);
        _activeObjects.Remove(obj);
    }

    /// <summary>
    /// Clear all pooled objects for a specific prefab.
    /// </summary>
    public void ClearPool(GameObject prefab)
    {
        if (prefab == null || !_poolDictionary.TryGetValue(prefab, out var queue)) return;

        while (queue.Count > 0)
        {
            var obj = queue.Dequeue();
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        _poolDictionary.Remove(prefab);
    }

    /// <summary>
    /// Clear all pools.
    /// </summary>
    public void ClearAllPools()
    {
        foreach (var kvp in _poolDictionary)
        {
            while (kvp.Value.Count > 0)
            {
                var obj = kvp.Value.Dequeue();
                if (obj != null)
                {
                    Destroy(obj);
                }
            }
        }

        _poolDictionary.Clear();
        _activeObjects.Clear();
    }
}
