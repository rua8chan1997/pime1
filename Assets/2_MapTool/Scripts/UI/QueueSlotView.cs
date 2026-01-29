using System;
using System.Linq;
using Game.Scripts.Level;
using MapTool.Data;
using MapTool.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MapTool.UI
{
    public class QueueSlotView : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI slotIdText;
        [SerializeField] private TMP_Dropdown itemDropdown;
        [SerializeField] private Button removeButton;
        [SerializeField] private TMP_Dropdown mechanicTypeDropdown;
        [SerializeField] private TMP_InputField mechanicValueInput;
        [SerializeField] private Button _upButton;
        [SerializeField] private Button _downButton;

        public event Action onUpButtonClicked;
        public event Action onDownButtonClicked;

        public event Action<SlotData> OnRemoveClicked;
        public event Action<SlotData, int> OnItemChanged; // slot, newItemId
        public event Action<SlotData, MechanicData> OnMechanicChanged; // slot, newMechanic

        private SlotData _slotData;
        private ItemDatabaseSO _itemDatabase;

        public void Initialize(SlotData slotData, bool isRequirement, ItemDatabaseSO itemDatabase, int index, int totalCount)
        {
            _slotData = slotData;
            _itemDatabase = itemDatabase;

            slotIdText.text = $"Order ID: {slotData.slotId}";
            removeButton.onClick.AddListener(() => OnRemoveClicked?.Invoke(_slotData));
            icon.sprite = _itemDatabase.allItems.FirstOrDefault(item => item.id == slotData.matchItemId)?.sprite;
            PopulateMechanicDropdown();
            mechanicTypeDropdown.onValueChanged.AddListener(HandleMechanicChange);
            mechanicValueInput.onEndEdit.AddListener(HandleMechanicChange);
            _upButton.onClick.AddListener(OnUpButtonClicked);
            _downButton.onClick.AddListener(OnDownButtonClicked);

            _upButton.gameObject.SetActive(index > 0);
            _downButton.gameObject.SetActive(index < totalCount - 1);

            if (isRequirement)
            {
                itemDropdown.gameObject.SetActive(true);
                PopulateItemDropdown();
                itemDropdown.onValueChanged.AddListener(HandleItemDropdownChange);
            }
            else
            {
                itemDropdown.gameObject.SetActive(false);
            }
        }

        private void PopulateMechanicDropdown()
        {
            mechanicTypeDropdown.ClearOptions();
            var validMechanics = MechanicHelper.GetValidMechanics(MechanicContext.Slot);
            var options = validMechanics.Select(m => new TMP_Dropdown.OptionData(m.ToString())).ToList();
            mechanicTypeDropdown.AddOptions(options);

            if (_slotData.mechanicData != null)
            {
                int currentIndex = validMechanics.IndexOf(_slotData.mechanicData.mechanicType);
                mechanicTypeDropdown.SetValueWithoutNotify(currentIndex >= 0 ? currentIndex : 0);
                mechanicValueInput.SetTextWithoutNotify(_slotData.mechanicData.requirement.ToString());
            }
            else
            {
                mechanicTypeDropdown.SetValueWithoutNotify(0);
                mechanicValueInput.SetTextWithoutNotify("0");
            }
        }

        public void PopulateItemDropdown()
        {
            itemDropdown.ClearOptions();

            //var options = _itemDatabase.allItems
            //    .Select(item => new TMP_Dropdown.OptionData(item.id.ToString(), item.sprite, color: Color.white))
            //    .Where(option => option.text != "0")
            //    .Where(option =>
            //    {
            //        var id = int.Parse(option.text);
            //        return !MapToolApp.Instance.MapDataManager.ValidItemIds.Contains(id) || id == _slotData.matchItemId;
            //    })
            //    .ToList();

            //itemDropdown.AddOptions(options);

            // Find the index corresponding to the current matchItemId
            int currentIndex = -1;
            for (int i = 0; i < itemDropdown.options.Count; i++)
            {
                if (int.Parse(itemDropdown.options[i].text) == _slotData.matchItemId)
                {
                    currentIndex = i;
                    break;
                }
            }

            if (currentIndex != -1)
            {
                itemDropdown.SetValueWithoutNotify(currentIndex);
            }
        }

        private void HandleItemDropdownChange(int dropdownIndex)
        {
            int newItemId = int.Parse(itemDropdown.options[dropdownIndex].text);
            OnItemChanged?.Invoke(_slotData, newItemId);
        }

        private void HandleMechanicChange(string ignored) { HandleMechanicChange(0); }
        private void HandleMechanicChange(int ignored)
        {
            var validMechanics = MechanicHelper.GetValidMechanics(MechanicContext.Slot);
            var selectedMechanic = validMechanics[mechanicTypeDropdown.value];

            var newMechanic = new MechanicData
            {
                mechanicType = selectedMechanic,
                requirement = int.TryParse(mechanicValueInput.text, out int val) ? val : 0
            };
            OnMechanicChanged?.Invoke(_slotData, newMechanic);
        }

        private void OnUpButtonClicked()
        {
            onUpButtonClicked?.Invoke();
        }

        private void OnDownButtonClicked()
        {
            onDownButtonClicked?.Invoke();
        }

        private bool IsValidItem(string itemId)
        {
            return true;
        }
    }
}
