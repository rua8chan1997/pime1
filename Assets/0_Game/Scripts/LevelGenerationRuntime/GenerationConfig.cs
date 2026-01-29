using System;

namespace Game.LevelGeneration{

    public static class GenerationConstants{
        public static float maxEmptyRandRatio = 2.8f;
        public static float minEmptyRandRatio = 2.5f;
    }

    [Serializable]
    public class GenerationConfig {
        public AreaConfig  area                 { get; set; }
        public LevelType   levelType            { get; set; }
        public int         blockerNumMin        { get; set; }
        public int         blockerNumMax        { get; set; }
        public GrillConfig grillConfig          { get; set; }
        public int         minRequire           { get; set; }
        public int         maxRequire           { get; set; }
        public int         minObjectTypeByGrill { get; set; }
        public int         maxObjectTypeByGrill { get; set; }
        public int         layerMax             {get;  set; }
        public int         maxLayerInPhase1     { get; set; }
        public PhaseData   phase1               { get; set; }
        public PhaseData   phase2               { get; set; }
        public PhaseData   phase3               { get; set; }
        public PhaseData   phase4               { get; set; }
        public PhaseData   phase5               { get; set; }
    }

    [Serializable]
    public class AreaConfig{
        public int max { get; set; }
        public int min { get; set; }
    }

    [Serializable]
    public class GrillConfig{
        public int max { get; set; }
        public int min { get; set; }

        public SpecialGrillConfig specialGrillConfig { get; set; }
    }

    [Serializable]
    public class SpecialGrillConfig{ // Su dung cho cac mechanic row / column, VD nhu move grill / drop grill. 
        public int maxBonus { get; set; }
        public int minBonus { get; set; }
        public int maxApply { get; set; }
        public int minApply { get; set; }
    }

    [Serializable]
    public class PhaseData{
        public float accumulatedMatch3    { get; set; } // percent
        public float satisfiedRequirement { get; set; } // percent
    }

    public enum LevelType{
        Easy,
        Normal,
        Normal2,
        LongEasy,
        ShortHard,
        Hard,
        SuperHard
    }
}