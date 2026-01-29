namespace MapTool.Generation
{
    using System.Collections.Generic;
    using System.Linq;
    using Game.Scripts.Level;
    using UnityEngine;

    public class GenerationToolTester : MonoBehaviour
    {
        [SerializeField] private bool generateFromConfig;
        [SerializeField] private OrderGenerationConfig config = new OrderGenerationConfig();
        [SerializeField] private List<int> orders = new List<int>();
        [SerializeField] private List<int> grillWaitDishCounts = new List<int>();
        [SerializeField] private int levelIndex = 1;
        [SerializeField] private LevelType levelType = LevelType.Normal;
        [SerializeField] private float cooldown = 300f;
        [SerializeField] private bool useRows = true;
        [SerializeField] private string outputPath = "Assets/GeneratedLevels/test_level.txt";
        [SerializeField] private int grillsPerRow = 3;

        [ContextMenu("Generate Level")]
        public void GenerateLevel()
        {
            LevelData data;
            if (generateFromConfig && config != null)
            {
                data = LevelGenerationPipeline.GenerateLevel(config);
            }
            else
            {
                var request = new LevelGenerationRequest(orders, BuildGrillSetups(), levelIndex, levelType, cooldown, useRows, grillsPerRow);
                data = GenerationTool.Generate(request);
            }
            GenerationTool.SaveToFile(data, outputPath);
        }

        private IReadOnlyList<GrillSetup> BuildGrillSetups()
        {
            return grillWaitDishCounts.Select(count => new GrillSetup(count)).ToList();
        }
    }
}

