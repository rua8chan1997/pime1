namespace Game.Gameplay.Utilities
{
    using UnityEngine;

    public static class LayerHelper
    {
        public const string DEFAULT_LAYER        =  "Default";
        public const string ITEM_LAYER           = "Item";
        public const string SLOT_LAYER           = "Slot";
        public const string COLLECTED_ITEM_LAYER = "CollectedItem";
        public const string ITEM_HIGHLIGHT       = "ItemHighlight";
        public const string MAIN_UI_LAYER        = "MainUI";

        public static void SetLayer(this SpriteRenderer sprite, string layer, int orderInLayer = 0)
        {
            sprite.sortingLayerID = SortingLayer.NameToID(layer);
            sprite.sortingOrder   = orderInLayer;
        }

        public static void SetLayer(this MeshRenderer mesh, string layer, int orderInLayer = 0)
        {
            mesh.sortingLayerID = SortingLayer.NameToID(layer);
            mesh.sortingOrder   = orderInLayer;
        }
    }
}