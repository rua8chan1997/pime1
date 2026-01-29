namespace Game.Manager.GameplayUI
{
    using Game.Gameplay.Combo;
    using Game.Gameplay.RequirementQueue;
    using TMPro;
    using UnityEngine;

    public class GameplayCanvas : MonoBehaviour
    {
        [SerializeField] private CooldownClock _cooldownClock;
        [SerializeField] private ComboUI _comboUI;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private TMP_Text _requirementProgressText;

        private RequirementSlotsManager _requirementSlotsManager;

        public void Init(float remainingTime, int level)
        {
            _cooldownClock.InitTimer(remainingTime);
            _levelText.text = $"Level {level}";
            if(GameManagerLucNN.ins.isUseLevelTime){
                _cooldownClock.gameObject.SetActive(true);
                _levelText.gameObject.SetActive(false);
            }
            else{
                _cooldownClock.gameObject.SetActive(false);
                _levelText.gameObject.SetActive(true);
            }
        }

        public void UpdateCooldownClock(float remainingSeconds)
        {
            _cooldownClock.UpdateTextTimer(remainingSeconds);
        }

        public ComboUI ComboUI => _comboUI;

        public void BindRequirementTracker(RequirementSlotsManager manager)
        {
            if (_requirementSlotsManager != null)
            {
                _requirementSlotsManager.OnRequirementProgressChanged -= UpdateRequirementProgress;
            }

            _requirementSlotsManager = manager;

            if (_requirementSlotsManager != null)
            {
                _requirementSlotsManager.OnRequirementProgressChanged += UpdateRequirementProgress;
                UpdateRequirementProgress(_requirementSlotsManager.CollectedRequirements,
                    _requirementSlotsManager.TotalRequirements);
            }
            else
            {
                UpdateRequirementProgress(0, 0);
            }
        }

        private void UpdateRequirementProgress(int collected, int total)
        {
            if (_requirementProgressText == null) return;
            _requirementProgressText.text = $"{collected}/{Mathf.Max(total, 0)}";
        }
    }
}