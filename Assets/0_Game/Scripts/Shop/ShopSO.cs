using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShopSO", menuName = "Game/ShopSO")]
public class ShopSO : ScriptableObject
{
    [SerializeField] private Sprite defaultCoinSprite;
    [SerializeField] private List<BundleIconWrapper> coinMappingList;

    private Dictionary<string, Sprite> _cache;

    private void BuildCacheIfNeeded()
    {
        if (_cache != null) return;

        _cache = new Dictionary<string, Sprite>();

        foreach (var w in coinMappingList)
        {
            if (string.IsNullOrEmpty(w.packId)) continue;
            if (_cache.ContainsKey(w.packId)) continue;

            _cache.Add(w.packId, w.icon);
        }
    }

    public Sprite GetSprite(string packId)
    {
        BuildCacheIfNeeded();

        if (!string.IsNullOrEmpty(packId) && _cache.TryGetValue(packId, out var sprite))
            return sprite;

        return defaultCoinSprite;
    }
    
    private static ShopSO _instance;

    public static ShopSO LoadFromResources()
    {
        if (_instance == null)
        {
            _instance = Resources.Load<ShopSO>("Shop/ShopSO"); 
        }

        return _instance;
    }

    public static Sprite GetSpriteByPackId(string packId)
    {
        var so = LoadFromResources();
        if (so == null)
        {
            Debug.LogError("ShopSO not found in Resources!");
            return null;
        }

        return so.GetSprite(packId);
    }
}

[Serializable]
public class BundleIconWrapper
{
    public string packId;
    public Sprite icon;
    public bool bestValue;
}