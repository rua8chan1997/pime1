namespace Game.Test
{
    using System.IO;
    using Game.Gameplay.Item;
    using Game.Gameplay.Utilities;
    using Game.Manager;
    using Game.Scripts.Level;
    using Newtonsoft.Json;
     
    using UnityEngine;

    public class ItemTest : MonoBehaviour
    {
        [Header("Data")] 
        [SerializeField] private LevelData _testLevelByRow;
        [SerializeField] private LevelData _testLevelByColumn;

        [Header("UI Parents")]
        [SerializeField] private Transform _rootParent;
        [SerializeField] private Transform _requirementSlotsParent;
        [SerializeField] private Transform _waitingSlotsParent;

        [SerializeField] private string _path;
        
        private LogicBoardManager _logicBoardManager;
        
        private                  ABaseItemController _itemController;
        private                  ABaseItemController _itemController2;
        private                  ABaseItemController _itemController3;

        private void Start()
        {
            _logicBoardManager = new LogicBoardManager(_rootParent, _requirementSlotsParent, _waitingSlotsParent);
            _logicBoardManager.CreateMap(_testLevelByRow);
            _logicBoardManager.ActiveMap();
        }

        private void Update()
        {
            _logicBoardManager.Update(Time.deltaTime);
        }

         
        public void GenerateTestLevelTxtFile1(int level)
        {
            string text = JsonConvert.SerializeObject(_testLevelByRow, Formatting.Indented);
            File.WriteAllText(_path + $"/Level_{level}.txt", text);
        }
        
         
        public void GenerateTestLevelTxtFile2(int level)
        {
            string text = JsonConvert.SerializeObject(_testLevelByRow, Formatting.Indented);
            File.WriteAllText(_path + $"/Level_{level}.txt", text);
        }

         
        public void Load(int level)
        {
            _testLevelByRow = AssetLoadingManager.GetLevelData(level);
        }
    }
}