using System;
using System.Collections.Generic;
using Game.Scripts.Level;
using MapTool.Data;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MapTool.UI
{
    public class QueueEditorView : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] private QueueSlotView slotPrefab;
        [SerializeField] private Transform waitingQueueContainer;
        [SerializeField] private TMP_InputField waitingShowedSlotsInput;
        [SerializeField] private Transform requirementQueueContainer;
        [SerializeField] private TMP_InputField requirementShowedSlotsInput;
        [SerializeField] private Button addWaitingSlotButton;
        [SerializeField] private Button addRequirementSlotButton;

        [Header("Databases")]
        [SerializeField] private ItemDatabaseSO itemDatabase;

        public event Action OnAddWaitingSlot;
        public event Action OnAddRequirementSlot;
        public event Action<SlotData, bool> OnUpCurrentSlot;
        public event Action<SlotData, bool> OnDownCurrentSlot;
        public event Action<bool, int> OnShowedSlotsChanged;
        public event Action<SlotData> OnRemoveSlot; // Can be used for both lists
        public event Action<SlotData, int> OnRequirementItemChanged;
        public event Action<SlotData, MechanicData> OnSlotMechanicChanged; // Sự kiện mới

        private List<QueueSlotView> _requirementSlots = new List<QueueSlotView>();

        private void Awake()
        {
            addWaitingSlotButton.onClick.AddListener(() => OnAddWaitingSlot?.Invoke());
            addRequirementSlotButton.onClick.AddListener(() => OnAddRequirementSlot?.Invoke());
            waitingShowedSlotsInput.onEndEdit.AddListener((val) => HandleShowedSlotsChanged(true, val));
            requirementShowedSlotsInput.onEndEdit.AddListener((val) => HandleShowedSlotsChanged(false, val));
        }

        public void RenderQueues(SlotList waitingList, SlotList requirementList)
        {
            waitingShowedSlotsInput.SetTextWithoutNotify(waitingList.showedSlots.ToString());
            requirementShowedSlotsInput.SetTextWithoutNotify(requirementList.showedSlots.ToString());

            RenderList(waitingQueueContainer, waitingList.listSlots, false);
            RenderList(requirementQueueContainer, requirementList.listSlots, true);
        }

        private void HandleShowedSlotsChanged(bool isWaitingList, string value)
        {
            if (int.TryParse(value, out int count))
            {
                OnShowedSlotsChanged?.Invoke(isWaitingList, count);
            }
        }

        private void RenderList(Transform container, List<SlotData> slots, bool isRequirement)
        {
            foreach (Transform child in container)
            {
                Destroy(child.gameObject);
            }

            _requirementSlots.Clear();

            for (int i = 0; i < slots.Count; i++)
            {
                var slotData = slots[i];
                QueueSlotView slotView = Instantiate(slotPrefab, container);
                slotView.Initialize(slotData, isRequirement, itemDatabase, i, slots.Count);

                slotView.OnRemoveClicked += (data) => OnRemoveSlot?.Invoke(data);
                slotView.OnMechanicChanged += (data, mechanic) => OnSlotMechanicChanged?.Invoke(data, mechanic); // Gán sự kiện

                bool isWaiting = !isRequirement;
                slotView.onUpButtonClicked += () => OnUpCurrentSlot?.Invoke(slotData, isWaiting);
                slotView.onDownButtonClicked += () => OnDownCurrentSlot?.Invoke(slotData, isWaiting);

                if (isRequirement)
                {
                    slotView.OnItemChanged += (data, newItemId) =>
                    {
                        OnRequirementItemChanged?.Invoke(data, newItemId);
                        PopulateItemsDropdown();
                    };
                    _requirementSlots.Add(slotView);
                }
            }
        }

        public void Show(bool show)
        {
            gameObject.SetActive(show);
        }

        public void PopulateItemsDropdown()
        {
            foreach (var slot in _requirementSlots)
            {
                slot.PopulateItemDropdown();
            }
        }
    }
}
