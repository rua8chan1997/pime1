namespace Game.Shop
{
    using System;
    using System.Collections.Generic;

    [Serializable]
    public class PackData
    {
        public string                  idPack;
        public string                  productId;
        public Dictionary<string, int> rewards;
        public float                   defaultPrice;
        
        public PackData(){
            rewards = new Dictionary<string, int>();
        }
    }

    public enum RewardType
    {
        Default = 0,
        Gold = 1,
        BoosterAddPlate = 2,
        BoosterShovel = 3,
        BoosterShuffle = 4,
        BoosterFridge = 5,
        unlimited_live = 6,
        
        PreBoosterHammer = 100,
        PreBoosterMagicWand = 101,
    }
}