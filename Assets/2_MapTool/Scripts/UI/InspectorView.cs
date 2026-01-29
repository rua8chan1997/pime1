using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Level;
using MapTool.Data;
using MapTool.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MapTool.UI
{
    public class InspectorView : MonoBehaviour
    {
        [Header("Level Settings")]
        [SerializeField] private GameObject levelSettingsPanel;
        [SerializeField] private TMP_InputField levelIndexInput;
        [SerializeField] private TMP_Dropdown levelTypeDropdown;
        [SerializeField] private TMP_InputField cooldownInput;

        [Header("Row/Column Details")]
        [SerializeField] private GameObject rowColumnContentPanel;
        [SerializeField] private TextMeshProUGUI rowColumnInfoText;
        [SerializeField] private TMP_InputField grillCountInputField;
        [SerializeField] private TMP_Dropdown rowColumnMechanicTypeDropdown;
        [SerializeField] private TMP_InputField rowColumnMechanicValueInput;
        [SerializeField] private Button removeRowColumnButton;
        [SerializeField] private Transform grillListContainer;
        [SerializeField] private GrillInfoEntryView grillInfoEntryPrefab;
        
        [Header("Grill Details")]
        [SerializeField] private GameObject grillContentPanel;
        [SerializeField] private TextMeshProUGUI grillInfoText;
        [SerializeField] private TextMeshProUGUI totalLayerText;
        [SerializeField] private TMP_Dropdown grillMechanicTypeDropdown;
        [SerializeField] private TMP_InputField grillMechanicValueInput;
        [SerializeField] private Transform itemContainer;
        [SerializeField] private ItemEntryView itemEntryPrefab;
        [SerializeField] private Button addItemButton;

        [Header("Feedback")]
        [SerializeField] private GameObject validationPanel;
        [SerializeField] private TextMeshProUGUI validationReportText;


        public event Action<int, LevelType, float> OnLevelSettingsChanged;
        public event Action<GrillRowColumn, int> OnGrillCountChanged;
        public event Action<GrillRowColumn, MechanicData> OnRowColumnMechanicChanged;
        public event Action<GrillRowColumn> OnRowColumnRemoved;
        public event Action<GrillData, ItemData, int> OnItemPlaced;
        public event Action<GrillData, MechanicData> OnGrillMechanicChanged;
        public event Action<GrillData> OnGrillRemoved;
        public event Action<GrillData> OnAddItemToGrillClicked;
        public event Action<GrillData, ItemData> OnRemoveItemFromGrillClicked;
        public event Action<ItemData, MechanicData> OnItemMechanicChanged;
        
        private GrillRowColumn _currentRowColumn;
        private GrillData _currentGrillData;

        private void Awake()
        {
            Clear();
            levelIndexInput.onEndEdit.AddListener(HandleLevelSettingsChanged);
            levelTypeDropdown.onValueChanged.AddListener(HandleLevelSettingsChanged);
            cooldownInput.onEndEdit.AddListener(HandleLevelSettingsChanged);

            grillCountInputField.onEndEdit.AddListener(HandleGrillCountInput);
            rowColumnMechanicTypeDropdown.onValueChanged.AddListener(HandleRowColumnMechanicChanged);
            rowColumnMechanicValueInput.onEndEdit.AddListener(HandleRowColumnMechanicChanged);
            removeRowColumnButton.onClick.AddListener(() => OnRowColumnRemoved?.Invoke(_currentRowColumn));
            
            grillMechanicTypeDropdown.onValueChanged.AddListener(HandleGrillMechanicChange);
            grillMechanicValueInput.onEndEdit.AddListener(HandleGrillMechanicChange);
            addItemButton.onClick.AddListener(() => OnAddItemToGrillClicked?.Invoke(_currentGrillData));

            PopulateLevelTypeDropdown();
        }

        public void DisplayLevelSettings(LevelData data)
        {
            if (data == null) return;
            HideAllPanels();
            levelSettingsPanel.SetActive(true);
            levelIndexInput.SetTextWithoutNotify(data.levelIndex.ToString());
            levelTypeDropdown.SetValueWithoutNotify((int)data.levelType);
            cooldownInput.SetTextWithoutNotify(data.cooldown.ToString());
        }

        public void DisplayRowColumn(GrillRowColumn data, bool isRowBased)
        {
            HideAllPanels();
            rowColumnContentPanel.SetActive(true);
            
            _currentRowColumn = data;
            _currentGrillData = null;
            
            rowColumnInfoText.text = $"Selected Row/Column ID: {data.rcId}";
            grillCountInputField.SetTextWithoutNotify(data.listGrill.Count.ToString());
            
            PopulateRowColumnMechanicDropdown(data);
            RenderGrillList(data, isRowBased);
        }

        public void DisplayGrill(GrillData data, ItemDatabaseSO itemDatabase)
        {
            HideAllPanels();
            grillContentPanel.SetActive(true);
            
            _currentGrillData = data;
            _currentRowColumn = null;

            rowColumnContentPanel.SetActive(false);
            grillContentPanel.SetActive(true);

            grillInfoText.text = $"Total Items: {data.listItems.Count(item => item.itemId != -1)}";
            totalLayerText.text = $"Total Layers: {MechanicLayerHelper.CalculateLayerCount(data)}";

            PopulateGrillMechanicDropdown();
            RenderItemSlots(itemDatabase, data.mechanicData.mechanicType);
        }

        private void RenderItemSlots(ItemDatabaseSO itemDatabase, MechanicType mechanicType)
        {
            foreach (Transform child in itemContainer)
            {
                Destroy(child.gameObject);
            }

            if (itemEntryPrefab == null || _currentGrillData == null) return;

            int count = 0;
            foreach (var itemData in _currentGrillData.listItems)
            {
                count++;
                var currentItemData = itemData; // Create a local copy for the closure
                ItemEntryView entry = Instantiate(itemEntryPrefab, itemContainer);
                entry.Initialize(currentItemData, itemDatabase, count % MechanicLayerHelper.GetMaxItemsPerLayer(mechanicType) == 0);

                
                entry.OnRemoveClicked += (item) => OnRemoveItemFromGrillClicked?.Invoke(_currentGrillData, item);
                entry.OnMechanicChanged += (item, mechanic) => OnItemMechanicChanged?.Invoke(item, mechanic); // Lắng nghe

                // Thêm logic thả item vào entry này
                var dropZone = entry.GetComponent<ItemSlotView>();
                if(dropZone != null)
                {
                    dropZone.OnItemDropped += (droppedIcon) =>
                    {
                        OnItemPlaced?.Invoke(_currentGrillData, currentItemData, droppedIcon.ItemData.id);
                        Destroy(droppedIcon.gameObject);
                    };
                }
            }
        }
        
        private void HandleLevelSettingsChanged(string ignored) { HandleLevelSettingsChanged(0); }
        private void HandleLevelSettingsChanged(int ignored)
        {
            int.TryParse(levelIndexInput.text, out var index);
            var type = (LevelType)levelTypeDropdown.value;
            float.TryParse(cooldownInput.text, out var cooldown);
            
            OnLevelSettingsChanged?.Invoke(index, type, cooldown);
        }

        private void HandleRowColumnMechanicChanged(string ignored) { HandleRowColumnMechanicChanged(0); }
        private void HandleRowColumnMechanicChanged(int ignored)
        {
            if (_currentRowColumn == null) return;
        
            var validMechanics = MechanicHelper.GetValidMechanics(MechanicContext.RowColumn);
            var selectedMechanic = validMechanics[rowColumnMechanicTypeDropdown.value];

            var newMechanic = new MechanicData
            {
                mechanicType = selectedMechanic,
                requirement = int.TryParse(rowColumnMechanicValueInput.text, out int val) ? val : 0
            };
            OnRowColumnMechanicChanged?.Invoke(_currentRowColumn, newMechanic);
        }

        private void HandleGrillCountInput(string input)
        {
            if (_currentRowColumn != null && int.TryParse(input, out int newCount) && newCount >= 0)
            {
                OnGrillCountChanged?.Invoke(_currentRowColumn, newCount);
            }
        }

        public void Clear()
        {
            _currentRowColumn = null;
            _currentGrillData = null;
            HideAllPanels();
        }

        public void ShowValidationReport(string report)
        {
            HideAllPanels();
            validationPanel.SetActive(true);
            validationReportText.text = report;
        }

        private void RenderGrillList(GrillRowColumn data, bool isRowBased)
        {
            foreach (Transform child in grillListContainer)
            {
                Destroy(child.gameObject);
            }

            if (grillInfoEntryPrefab == null) return;

            for (int i = 0; i < data.listGrill.Count; i++)
            {
                var grillData = data.listGrill[i];
                grillData.position = isRowBased ? new Vector2Int(i, data.rcId) : new Vector2Int(data.rcId, i);
                GrillInfoEntryView entry = Instantiate(grillInfoEntryPrefab, grillListContainer);
                entry.Initialize(grillData);
                
                entry.OnMechanicChanged += (d, m) => OnGrillMechanicChanged?.Invoke(d, m);
                entry.OnRemoveClicked += (d) => OnGrillRemoved?.Invoke(d);
            }
        }

        private void HandleGrillMechanicChange(string ignored) { HandleGrillMechanicChange(0); }
        private void HandleGrillMechanicChange(int ignored)
        {
            if (_currentGrillData == null) return;

            var validMechanics = MechanicHelper.GetValidMechanics(MechanicContext.Grill);
            var selectedMechanic = validMechanics[grillMechanicTypeDropdown.value];
        
            var newMechanic = new MechanicData
            {
                mechanicType = selectedMechanic,
                requirement = int.TryParse(grillMechanicValueInput.text, out int val) ? val : 0
            };
            OnGrillMechanicChanged?.Invoke(_currentGrillData, newMechanic);
        }

        private void PopulateLevelTypeDropdown()
        {
            levelTypeDropdown.ClearOptions();
            var options = Enum.GetNames(typeof(LevelType))
                .Select(name => new TMP_Dropdown.OptionData(name))
                .ToList();
            levelTypeDropdown.AddOptions(options);
        }

        private void PopulateRowColumnMechanicDropdown(GrillRowColumn data)
        {
            rowColumnMechanicTypeDropdown.ClearOptions();
            var validMechanics = MechanicHelper.GetValidMechanics(MechanicContext.RowColumn);
            var options = validMechanics.Select(m => new TMP_Dropdown.OptionData(m.ToString())).ToList();
            rowColumnMechanicTypeDropdown.AddOptions(options);
        
            int currentIndex = validMechanics.IndexOf(data.mechanicData.mechanicType);
            rowColumnMechanicTypeDropdown.SetValueWithoutNotify(currentIndex >= 0 ? currentIndex : 0);
            rowColumnMechanicValueInput.SetTextWithoutNotify(data.mechanicData.requirement.ToString());
        }

        private void PopulateGrillMechanicDropdown()
        {
            grillMechanicTypeDropdown.ClearOptions();
            var validMechanics = MechanicHelper.GetValidMechanics(MechanicContext.Grill);
            var options = validMechanics.Select(m => new TMP_Dropdown.OptionData(m.ToString())).ToList();
            grillMechanicTypeDropdown.AddOptions(options);
        
            int currentIndex = validMechanics.IndexOf(_currentGrillData.mechanicData.mechanicType);
            grillMechanicTypeDropdown.SetValueWithoutNotify(currentIndex >= 0 ? currentIndex : 0);
            grillMechanicValueInput.SetTextWithoutNotify(_currentGrillData.mechanicData.requirement.ToString());
        }

        private void HideAllPanels()
        {
            levelSettingsPanel.SetActive(false);
            rowColumnContentPanel.SetActive(false);
            grillContentPanel.SetActive(false);
            validationPanel.SetActive(false);
        }
    }
}
