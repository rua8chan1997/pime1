using System;
using MapTool.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using Game.Scripts.Level;
using MapTool.Core;

namespace MapTool.UI
{
    public class ItemEntryView : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private TextMeshProUGUI itemInfoText;
        [SerializeField] private Button removeButton;
        [SerializeField] private Image itemImage;
        [SerializeField] private TMP_Dropdown mechanicTypeDropdown;
        [SerializeField] private TMP_InputField mechanicValueInput;
        [SerializeField] private GameObject _separator;

        public event Action<ItemData> OnRemoveClicked;
        public event Action<ItemData, MechanicData> OnMechanicChanged;
        
        private ItemData _itemData;
        private ItemDatabaseSO _itemDatabase;

        public void Initialize(ItemData itemData, ItemDatabaseSO itemDatabase, bool isSeparator)
        {
            _itemData = itemData;
            _itemDatabase = itemDatabase;
            _separator.SetActive(isSeparator);
            removeButton.onClick.RemoveAllListeners();
            removeButton.onClick.AddListener(() => OnRemoveClicked?.Invoke(_itemData));

            mechanicTypeDropdown.onValueChanged.RemoveAllListeners();
            mechanicValueInput.onEndEdit.RemoveAllListeners();
            mechanicTypeDropdown.onValueChanged.AddListener(HandleMechanicChange);
            mechanicValueInput.onEndEdit.AddListener(HandleMechanicChange);

            UpdateVisuals();
            PopulateMechanicDropdown();
        }

        public void UpdateVisuals()
        {
            if (_itemDatabase == null || _itemDatabase.allItems == null)
            {
                // Ensure text is set even if database isn't ready
                itemInfoText.text = "[No DB]";
                itemImage.sprite = null;
                itemImage.color = new Color(1, 1, 1, 0.5f);
                return;
            }
            
            var itemDef = _itemDatabase.allItems.FirstOrDefault(i => i != null && i.id == _itemData.itemId);
            if (itemDef != null)
            {
                itemInfoText.text = itemDef.id.ToString();
                itemImage.sprite = itemDef.sprite;
                itemImage.color = Color.white;
            }
            else
            {
                itemInfoText.text = "[Empty]";
                itemImage.sprite = null;
                itemImage.color = new Color(1,1,1,0.5f);
            }
        }
        
        private void PopulateMechanicDropdown()
        {
            mechanicTypeDropdown.ClearOptions();
            var validMechanics = MechanicHelper.GetValidMechanics(MechanicContext.Item);
            var options = validMechanics.Select(m => new TMP_Dropdown.OptionData(m.ToString())).ToList();
            mechanicTypeDropdown.AddOptions(options);

            if (_itemData.mechanicData != null)
            {
                int currentIndex = validMechanics.IndexOf(_itemData.mechanicData.mechanicType);
                mechanicTypeDropdown.SetValueWithoutNotify(currentIndex >= 0 ? currentIndex : 0);
                mechanicValueInput.SetTextWithoutNotify(_itemData.mechanicData.requirement.ToString());
            }
            else
            {
                mechanicTypeDropdown.SetValueWithoutNotify(0);
                mechanicValueInput.SetTextWithoutNotify("0");
            }
        }

        private void HandleMechanicChange(string ignored) { HandleMechanicChange(0); }
        private void HandleMechanicChange(int ignored)
        {
            var validMechanics = MechanicHelper.GetValidMechanics(MechanicContext.Item);
            var selectedMechanic = validMechanics[mechanicTypeDropdown.value];

            var newMechanic = new MechanicData
            {
                mechanicType = selectedMechanic,
                requirement = int.TryParse(mechanicValueInput.text, out int val) ? val : 0
            };
            OnMechanicChanged?.Invoke(_itemData, newMechanic);
        }
    }
}
