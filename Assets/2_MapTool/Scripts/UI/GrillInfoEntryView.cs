using System;
using System.Linq;
using Game.Scripts.Level;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MapTool.UI
{
    public class GrillInfoEntryView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI slotIdText;
        [SerializeField] private TMP_Dropdown mechanicTypeDropdown;
        [SerializeField] private TMP_InputField mechanicValueInput;
        [SerializeField] private TextMeshProUGUI itemCountText;
        [SerializeField] private Button removeButton; // Thêm nút Remove

        public event Action<GrillData, MechanicData> OnMechanicChanged;
        public event Action<GrillData> OnRemoveClicked; // Sự kiện mới
        
        private GrillData _grillData;

        public void Initialize(GrillData grillData)
        {
            _grillData = grillData;

            // Unsubscribe from old events to prevent issues when re-rendering list
            mechanicTypeDropdown.onValueChanged.RemoveAllListeners();
            mechanicValueInput.onEndEdit.RemoveAllListeners();
            removeButton.onClick.RemoveAllListeners(); // Dọn dẹp listener cũ
            
            if (_grillData.grillId == -1)
            {
                // Slot is empty
                slotIdText.text = $"Slot {grillData.position.x}:"; // Assuming position.x is the index for now
                mechanicTypeDropdown.gameObject.SetActive(false);
                mechanicValueInput.gameObject.SetActive(false);
                itemCountText.text = "[Empty]";
                removeButton.gameObject.SetActive(false); // Ẩn nút remove khi slot trống
            }
            else
            {
                // Slot has a grill
                slotIdText.text = $"Slot {grillData.position.x}:";
                mechanicTypeDropdown.gameObject.SetActive(true);
                mechanicValueInput.gameObject.SetActive(true);
                itemCountText.text = $"Items: {_grillData.listItems.Count(item => item.itemId != -1)}/{_grillData.listItems.Count}";
                removeButton.gameObject.SetActive(true); // Hiện nút remove

                PopulateMechanicDropdown();
                
                // Subscribe to new events
                mechanicTypeDropdown.onValueChanged.AddListener(HandleMechanicChange);
                mechanicValueInput.onEndEdit.AddListener(HandleMechanicChange);
                removeButton.onClick.AddListener(() => OnRemoveClicked?.Invoke(_grillData)); // Gán sự kiện
            }
        }
        
        private void PopulateMechanicDropdown()
        {
            // Luôn xóa và điền lại options để đảm bảo chính xác
            mechanicTypeDropdown.ClearOptions();
            var options = Enum.GetNames(typeof(MechanicType))
                .Select(name => new TMP_Dropdown.OptionData(name))
                .ToList();
            mechanicTypeDropdown.AddOptions(options);
            
            mechanicTypeDropdown.SetValueWithoutNotify((int)_grillData.mechanicData.mechanicType);
            mechanicValueInput.SetTextWithoutNotify(_grillData.mechanicData.requirement.ToString());
        }

        private void HandleMechanicChange(string ignored) { HandleMechanicChange(0); }
        private void HandleMechanicChange(int ignored)
        {
            var newMechanic = new MechanicData
            {
                mechanicType = (MechanicType)mechanicTypeDropdown.value,
                requirement = int.TryParse(mechanicValueInput.text, out int val) ? val : 0
            };
            OnMechanicChanged?.Invoke(_grillData, newMechanic);
        }
    }
}
