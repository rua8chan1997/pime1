using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MapTool.UI
{
    public struct AutoGenerateSettings
    {
        public bool IsRowBased;
        public int GrillCount;
        public int OrderCount;
        public int OrderTypeCount;
        public int MaxDishPerGrill;
        public int Empty;
    }

    public class NewMapView : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private Toggle rowBasedToggle;
        [SerializeField] private TMP_InputField grillCountInput;
        [SerializeField] private TMP_InputField orderCountInput;
        [SerializeField] private TMP_InputField orderTypeCountInput;
        [SerializeField] private TMP_InputField maxDishPerGrillInput;
        [SerializeField] private TMP_InputField emptyInput;
        [SerializeField] private Button createButton;
        [SerializeField] private Button backButton;

        public event Action<AutoGenerateSettings> OnAutoGenerateMap;
        public event Action OnBackClicked;

        private void Awake()
        {
            if (createButton != null)
            {
                createButton.onClick.AddListener(HandleCreateButtonClick);
            }
            if (backButton != null)
            {
                backButton.onClick.AddListener(() => OnBackClicked?.Invoke());
            }
        }

        private void HandleCreateButtonClick()
        {
            if (!TryParsePositiveInt(grillCountInput, out int grillCount)) return;
            if (!TryParsePositiveInt(orderCountInput, out int orderCount)) return;
            if (!TryParsePositiveInt(orderTypeCountInput, out int orderTypeCount)) return;
            if (!TryParsePositiveInt(maxDishPerGrillInput, out int maxDishPerGrill)) return;
            if (!TryParsePositiveInt(emptyInput, out int empty)) return;

            var autoSettings = new AutoGenerateSettings
            {
                IsRowBased = rowBasedToggle != null && rowBasedToggle.isOn,
                GrillCount = grillCount,
                OrderCount = orderCount,
                OrderTypeCount = orderTypeCount,
                MaxDishPerGrill = maxDishPerGrill,
                Empty = empty
            };
            OnAutoGenerateMap?.Invoke(autoSettings);
        }

        private bool TryParsePositiveInt(TMP_InputField inputField, out int value)
        {
            value = 0;
            if (inputField == null)
            {
                return false;
            }

            return int.TryParse(inputField.text, out value) && value > 0;
        }

        public void Show(bool show)
        {
            gameObject.SetActive(show);
        }

        public void SetBackButtonVisibility(bool isVisible)
        {
            if(backButton != null)
                backButton.gameObject.SetActive(isVisible);
        }
    }
}
