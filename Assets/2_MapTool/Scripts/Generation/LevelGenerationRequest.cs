namespace MapTool.Generation
{
    using System.Collections.Generic;
    using Game.Scripts.Level;

    public class LevelGenerationRequest
    {
        public LevelGenerationRequest(IReadOnlyList<int> orders, IReadOnlyList<GrillSetup> grills, int levelIndex = 1, LevelType levelType = LevelType.Normal, float cooldown = 300f, bool useRows = true, int grillsPerRow = 3, int empty = 2)
        {
            Orders = orders;
            Grills = grills;
            LevelIndex = levelIndex;
            LevelType = levelType;
            Cooldown = cooldown;
            UseRows = useRows;
            GrillsPerRow = grillsPerRow < 1 ? 1 : grillsPerRow;
            Empty = empty;
        }

        public IReadOnlyList<int> Orders { get; }
        public IReadOnlyList<GrillSetup> Grills { get; }
        public int LevelIndex { get; }
        public LevelType LevelType { get; }
        public float Cooldown { get; }
        public bool UseRows { get; }
        public int GrillsPerRow { get; }
        public int Empty { get; }
    }

    public class GrillSetup
    {
        public GrillSetup(int waitDishCount)
        {
            WaitDishCount = waitDishCount < 0 ? 0 : waitDishCount;
        }

        public int WaitDishCount { get; }
    }
}

