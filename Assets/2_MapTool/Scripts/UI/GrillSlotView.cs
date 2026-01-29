using System;
using System.Collections.Generic;
using Falcon.Helpers.Devkit;
using Game.Scripts.Level;
using MapTool.Core;
using MapTool.Data;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MapTool.UI
{
    // This component no longer needs event handlers. It's just a data container with visual logic.
    public class GrillSlotView : MonoBehaviour
        , IDropHandler
    {
        [SerializeField] private SpriteRenderer emptySlotSprite;
        [SerializeField] private SpriteRenderer grillSprite;
        [SerializeField] private GameObject itemIconPrefab;
        [SerializeField] private GameObject layerDishPrefab;
        [SerializeField] private float itemHorizontalSpacing = 0.32f;
        [SerializeField] private float layerSpacing = 0.35f;
        [SerializeField] private float itemIconScale = 0.35f;
        [SerializeField] private float layerDishOffsetY = -0.14f;
        [SerializeField] private float layerDishScale = 0.7f;
        [SerializeField] private BoxCollider2D boxCollider2D;

        public int SlotIndex { get; private set; }
        public RowColumnView ParentView { get; private set; }
        public GrillData GrillData { get; private set; }
        public event Action<DraggableItemIcon, PointerEventData> OnItemDropped;
        public event Action<int, PointerEventData> OnLayerClicked;

        private struct IconInstance
        {
            public GameObject GameObject;
            public bool FromPool;
        }

        private readonly List<IconInstance> _itemIcons = new List<IconInstance>();
        private readonly List<IconInstance> _layerDishes = new List<IconInstance>();
        private Transform _itemIconContainer;
        private ItemDatabaseSO _itemDatabase;
        private List<List<ItemData>> _layerCache = new List<List<ItemData>>();
        private int _maxItemsPerLayerCache;
        private readonly Dictionary<int, SpriteRenderer> _iconRenderers = new Dictionary<int, SpriteRenderer>();

        public void Initialize(int slotIndex, RowColumnView parentView, GrillData grillData, ItemDatabaseSO itemDatabase)
        {
            SlotIndex = slotIndex;
            ParentView = parentView;
            GrillData = grillData; // Lưu lại dữ liệu
            gameObject.name = $"GrillSlot_{slotIndex}";
            boxCollider2D.size = new Vector2(GetMaxItemsPerLayer(), 2);
            _itemDatabase = itemDatabase;
        }
        
        public void DisplayGrill(Sprite sprite)
        {
            if (sprite != null)
            {
                grillSprite.gameObject.SetActive(true);
                grillSprite.sprite = sprite;
                emptySlotSprite.gameObject.SetActive(false);
            }
            else
            {
                DisplayEmpty();
            }
        }

        public void DisplayEmpty()
        {
            grillSprite.gameObject.SetActive(false);
            emptySlotSprite.gameObject.SetActive(true);
        }

        public void OnDrop(PointerEventData eventData)
        {
            var draggableItem = eventData.pointerDrag?.GetComponent<DraggableItemIcon>();
            if (draggableItem != null)
            {
                OnItemDropped?.Invoke(draggableItem, eventData);
            }
        }

        public void DisplayItems(List<ItemData> items, LayerFilterState filter)
        {
            ClearLayerDishes();
            ClearItemIcons();
            if (items == null || _itemDatabase == null || GrillData == null) return;
            int maxItemsPerLayer = MechanicLayerHelper.GetMaxItemsPerLayer(GrillData.mechanicData?.mechanicType ?? MechanicType.Normal);
            if (maxItemsPerLayer <= 0) return;

            Transform container = EnsureItemContainer();
            var layers = BuildLayers(items, maxItemsPerLayer);
            _layerCache = layers;
            _maxItemsPerLayerCache = maxItemsPerLayer;
            foreach (int layerIndex in GetVisibleLayerIndices(layers.Count, filter))
            {
                var layer = layers[layerIndex];
                if (layer.Count == 0) continue;

                float layerOffsetY = -layerIndex * layerSpacing;
                if (layerIndex > 0)
                {
                    var dishInstance = SpawnLayerDish($"LayerDish_{SlotIndex}_L{layerIndex}", container);
                    GameObject dish = dishInstance.GameObject;
                    dish.transform.localPosition = new Vector3(0, layerOffsetY + layerDishOffsetY, 0);
                    dish.transform.localScale = Vector3.one * layerDishScale;
                    SpriteRenderer dishRenderer = dish.GetOrAddComponent<SpriteRenderer>();
                    dishRenderer.sortingLayerID = grillSprite?.sortingLayerID ?? 0;
                    dishRenderer.sortingOrder = (grillSprite != null ? grillSprite.sortingOrder : 0) + layerIndex;
                    var handler = dish.GetOrAddComponent<LayerDishClickHandler>();
                    handler.Initialize(this, layerIndex);
                    handler.OnClicked += (layerIdx, eventData) => NotifyLayerClicked(layerIdx, eventData);
                    _layerDishes.Add(dishInstance);
                }
                float startX = -(layer.Count - 1) * 0.5f * itemHorizontalSpacing;

                for (int itemIndex = 0; itemIndex < layer.Count; itemIndex++)
                {
                    var data = layer[itemIndex];
                    if (data == null) continue;
                    var definition = _itemDatabase.FindById(data.itemId);
                    if (definition == null || definition.sprite == null) continue;

                    var iconInstance = SpawnIcon($"ItemIcon_{SlotIndex}_L{layerIndex}_I{itemIndex}", container);
                    GameObject icon = iconInstance.GameObject;
                    icon.transform.localPosition = new Vector3(startX + itemIndex * itemHorizontalSpacing, layerOffsetY, 0);
                    icon.transform.localScale = Vector3.one * itemIconScale;

                    SpriteRenderer renderer = icon.GetOrAddComponent<SpriteRenderer>();
                    renderer.sprite = definition.sprite;
                    renderer.sortingLayerID = grillSprite?.sortingLayerID ?? 0;
                    renderer.sortingOrder = (grillSprite != null ? grillSprite.sortingOrder : 0) + layerIndex + itemIndex + 1;
                    int listIndex = layerIndex * maxItemsPerLayer + itemIndex;
                    _iconRenderers[listIndex] = renderer;

                    var clickHandler = icon.GetOrAddComponent<GrillItemClickHandler>();
                    clickHandler.Initialize(this, layerIndex, itemIndex, listIndex);
                    _itemIcons.Add(iconInstance);
                }
            }
        }

        private Transform EnsureItemContainer()
        {
            if (_itemIconContainer == null)
            {
                GameObject container = new GameObject("ItemIcons");
                container.transform.SetParent(transform, false);
                _itemIconContainer = container.transform;
            }
            return _itemIconContainer;
        }

        private IconInstance SpawnIcon(string name, Transform parent)
        {
            GameObject icon;
            bool fromPool = false;
            if (itemIconPrefab != null)
            {
                icon = GameManagerLucNN.ins.Rent(itemIconPrefab, parent);
                fromPool = true;
            }
            else
            {
                icon = new GameObject(name);
                icon.transform.SetParent(parent, false);
            }
            icon.name = name;
            return new IconInstance { GameObject = icon, FromPool = fromPool };
        }

        private IconInstance SpawnLayerDish(string name, Transform parent)
        {
            GameObject dish;
            bool fromPool = false;
            if (layerDishPrefab != null)
            {
                dish = GameManagerLucNN.ins.Rent(layerDishPrefab, parent);
                fromPool = true;
            }
            else
            {
                dish = new GameObject(name);
                dish.transform.SetParent(parent, false);
            }
            dish.name = name;
            return new IconInstance { GameObject = dish, FromPool = fromPool };
        }

        private void ClearItemIcons()
        {
            for (int i = 0; i < _itemIcons.Count; i++)
            {
                var iconInstance = _itemIcons[i];
                if (iconInstance.GameObject == null) continue;
                if (iconInstance.FromPool)
                {
                    GameManagerLucNN.ins.Return(iconInstance.GameObject);
                }
                else
                {
                    Destroy(iconInstance.GameObject);
                }
            }
            _itemIcons.Clear();
            _layerCache.Clear();
            _maxItemsPerLayerCache = 0;
            _iconRenderers.Clear();
        }

        private void ClearLayerDishes()
        {
            for (int i = 0; i < _layerDishes.Count; i++)
            {
                var dishInstance = _layerDishes[i];
                if (dishInstance.GameObject == null) continue;
                if (dishInstance.FromPool)
                {
                    GameManagerLucNN.ins.Return(dishInstance.GameObject);
                }
                else
                {
                    Destroy(dishInstance.GameObject);
                }
            }
            _layerDishes.Clear();
        }

        private int GetMaxItemsPerLayer()
        {
            var mechanic = GrillData?.mechanicData?.mechanicType ?? MechanicType.Normal;
            switch (mechanic)
            {
                case MechanicType.SingleGrill:
                    return 1;
                case MechanicType.Conveyor:
                    return 999;
                case MechanicType.CountdownGrill:
                case MechanicType.AdsGrill:
                case MechanicType.WoodenTray:
                case MechanicType.AutoGrill:
                case MechanicType.Normal:
                case MechanicType.UnlockGrill:
                case MechanicType.MoveGrill:
                default:
                    return 3;
            }
        }

        public bool TryGetSlotIndexAtPosition(Vector2 worldPosition, out int layerIndex, out int slotIndex)
        {
            layerIndex = slotIndex = -1;
            if (GrillData == null) return false;
            Vector3 localPoint = transform.InverseTransformPoint(worldPosition);
            int maxPerLayer = _maxItemsPerLayerCache > 0 ? _maxItemsPerLayerCache : GetMaxItemsPerLayer();
            if (maxPerLayer <= 0) return false;
            int calculatedLayerCount = Mathf.Max(1, Mathf.Max(_layerCache.Count, MechanicLayerHelper.CalculateLayerCount(GrillData)));
            float normalizedY = -localPoint.y;
            layerIndex = Mathf.RoundToInt(normalizedY / layerSpacing);
            layerIndex = Mathf.Clamp(layerIndex, 0, calculatedLayerCount - 1);

            bool isConveyor = GrillData.mechanicData?.mechanicType == MechanicType.Conveyor;
            float startX;
            float rawSlot;
            if (isConveyor)
            {
                int slotCount = GetSlotCountForLayer(layerIndex, maxPerLayer);
                startX = -(slotCount - 1) * 0.5f * itemHorizontalSpacing;
                float relativeX = localPoint.x - startX;
                rawSlot = slotCount <= 1 ? 0f : relativeX / itemHorizontalSpacing;
                slotIndex = Mathf.RoundToInt(rawSlot);
                slotIndex = Mathf.Clamp(slotIndex, 0, slotCount - 1);
            }
            else
            {
                startX = -(maxPerLayer - 1) * 0.5f * itemHorizontalSpacing;
                float relativeX = localPoint.x - startX;
                rawSlot = maxPerLayer <= 1 ? 0f : relativeX / itemHorizontalSpacing;
                slotIndex = Mathf.RoundToInt(rawSlot);
                slotIndex = Mathf.Clamp(slotIndex, 0, maxPerLayer - 1);
            }

            return true;
        }

        public int ConvertToListIndex(int layerIndex, int slotIndex)
        {
            int maxPerLayer = _maxItemsPerLayerCache > 0 ? _maxItemsPerLayerCache : GetMaxItemsPerLayer();
            if (maxPerLayer <= 0) maxPerLayer = 1;
            int clampedLayer = Mathf.Max(0, layerIndex);
            int clampedSlot = Mathf.Clamp(slotIndex, 0, maxPerLayer - 1);
            return clampedLayer * maxPerLayer + clampedSlot;
        }

        public SpriteRenderer GetIconRenderer(int listIndex)
        {
            return _iconRenderers.TryGetValue(listIndex, out var renderer) ? renderer : null;
        }

        private int GetSlotCountForLayer(int layerIndex, int maxPerLayer)
        {
            int count = 0;
            if (_layerCache != null && layerIndex >= 0 && layerIndex < _layerCache.Count)
            {
                var layer = _layerCache[layerIndex];
                if (layer != null)
                {
                    count = layer.Count;
                }
            }

            if (count <= 0 && GrillData?.listItems != null)
            {
                int startIndex = layerIndex * maxPerLayer;
                if (startIndex < GrillData.listItems.Count)
                {
                    count = Mathf.Min(GrillData.listItems.Count - startIndex, maxPerLayer);
                }
            }

            count = Mathf.Min(count, maxPerLayer);
            return Mathf.Max(1, count);
        }

        public int MaxItemsPerLayerCached => _maxItemsPerLayerCache > 0 ? _maxItemsPerLayerCache : GetMaxItemsPerLayer();

        public void NotifyLayerClicked(int layerIndex, PointerEventData eventData)
        {
            OnLayerClicked?.Invoke(layerIndex, eventData);
        }

        private List<List<ItemData>> BuildLayers(List<ItemData> items, int maxPerLayer)
        {
            var layers = new List<List<ItemData>>();
            if (items == null || maxPerLayer <= 0) return layers;

            List<ItemData> currentLayer = null;
            foreach (var item in items)
            {
                if (currentLayer == null || currentLayer.Count >= maxPerLayer)
                {
                    currentLayer = new List<ItemData>();
                    layers.Add(currentLayer);
                }

                currentLayer.Add(item);
            }

            return layers;
        }

        private IEnumerable<int> GetVisibleLayerIndices(int totalLayers, LayerFilterState filter)
        {
            if (totalLayers <= 0) yield break;

            switch (filter.Mode)
            {
                case LayerFilterMode.All:
                    for (int i = 0; i < totalLayers; i++)
                    {
                        yield return i;
                    }
                    break;
                case LayerFilterMode.Layer:
                    if (filter.LayerIndex >= 0 && filter.LayerIndex < totalLayers)
                    {
                        yield return filter.LayerIndex;
                    }
                    break;
                case LayerFilterMode.Default:
                default:
                    yield return 0;
                    if (totalLayers > 1)
                    {
                        yield return 1;
                    }
                    break;
            }
        }
    }

    internal class LayerDishClickHandler : MonoBehaviour, IPointerClickHandler
    {
        public event Action<int, PointerEventData> OnClicked;
        private GrillSlotView _slotView;
        private int _layerIndex;

        public void Initialize(GrillSlotView slotView, int layerIndex)
        {
            _slotView = slotView;
            _layerIndex = layerIndex;
            var collider = GetComponent<BoxCollider2D>() ?? gameObject.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(1.5f, 0.8f);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            OnClicked?.Invoke(_layerIndex, eventData);
        }
    }

    public class GrillItemClickHandler : MonoBehaviour
    {
        public GrillSlotView SlotView { get; private set; }
        public int LayerIndex { get; private set; }
        public int SlotIndex { get; private set; }
        public int ListIndex { get; private set; }

        public void Initialize(GrillSlotView slotView, int layerIndex, int slotIndex, int listIndex)
        {
            SlotView = slotView;
            LayerIndex = layerIndex;
            SlotIndex = slotIndex;
            ListIndex = listIndex;
            var collider = GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = gameObject.AddComponent<BoxCollider2D>();
            }
            collider.isTrigger = true;
            collider.size = new Vector2(0.6f, 1.4f);
        }
    }
}
