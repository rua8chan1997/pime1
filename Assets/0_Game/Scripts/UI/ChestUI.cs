namespace Game.UI
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;
    using Hole_Master_3.Scripts.Bubble;
    using Spine.Unity;

    public class ChestUI : MonoBehaviour
    {
        [SerializeField] private Button                 _chestClickButton;
        [SerializeField] private SkeletonGraphic        _graphic;
        [SerializeField] private string[]               _chestNames;
        [SerializeField] private BubbleRewardController _bubbleRewardController;

        private void Awake()
        {
            _chestClickButton.onClick.RemoveAllListeners();
            _chestClickButton.onClick.AddListener(OnChestClick);
        }

        private void OnChestClick()
        {

        }
    }
}