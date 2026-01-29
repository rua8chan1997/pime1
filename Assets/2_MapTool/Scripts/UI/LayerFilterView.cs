using System;
using System.Collections.Generic;
using MapTool.Core;
using TMPro;
using UnityEngine;

namespace MapTool.UI
{
    public class LayerFilterView : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown layerDropdown;

        private readonly List<LayerFilterState> _options = new List<LayerFilterState>();
        private bool _isUpdatingDropdown;

        public event Action<LayerFilterState> OnSelectionChanged;

        public void SetOptions(int maxLayerIndex, LayerFilterState currentState)
        {
            if (layerDropdown == null) return;

            _isUpdatingDropdown = true;
            _options.Clear();
            var displayNames = new List<string>
            {
                "Default (layers 0-1)",
                "All layers"
            };

            _options.Add(new LayerFilterState(LayerFilterMode.Default));
            _options.Add(new LayerFilterState(LayerFilterMode.All));

            for (int layer = 0; layer <= maxLayerIndex; layer++)
            {
                displayNames.Add($"Layer {layer}");
                _options.Add(new LayerFilterState(LayerFilterMode.Layer, layer));
            }

            layerDropdown.ClearOptions();
            layerDropdown.AddOptions(displayNames);

            int index = _options.FindIndex(option => option.Equals(currentState));
            if (index == -1)
            {
                index = 0;
            }

            layerDropdown.SetValueWithoutNotify(index);
            layerDropdown.onValueChanged.RemoveAllListeners();
            layerDropdown.onValueChanged.AddListener(HandleDropdownChanged);
            _isUpdatingDropdown = false;
        }

        private void HandleDropdownChanged(int selectedIndex)
        {
            if (_isUpdatingDropdown || selectedIndex < 0 || selectedIndex >= _options.Count) return;
            OnSelectionChanged?.Invoke(_options[selectedIndex]);
        }
    }
}

