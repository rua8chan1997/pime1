namespace Game.Shop
{
    using Falcon.Modules.Core.RemoteConfig;

    public class RemoteShopConfig : IFalconConfig
    {
        public string shopConfig =
            // Coin Packs
            "Coin_1_99/gold_1_99:1.99:1_500|" +
            "Coin_4_99/gold_4_99:4.99:1_1500|" +
            "Coin_9_99/gold_9_99:9.99:1_3500|" +
            "Coin_24_99/gold_24_99:24.99:1_10000|" +
            "Coin_49_99/gold_49_99:49.99:1_25000|" +
            "Coin_99_99/gold_99_99:99.99:1_60000|" +

            // Remove ADS
            "Remove_ADS/remove_ads:7.99:|" +

            // Remove ADS Bundle
            "Remove_ADS_Bundle/remove_ads_bundle:9.99:1_2000,3_2,4_2,5_2|" +

            // Starter Pack
            "Starter_Pack/starter_pack:2.99:1_1000,3_1,4_1,5_1|" +

            // Bundle Packs
            "S_Bundle/s_bundle:9.99:1_3000,3_1,4_1,5_1,6_3600000|" +
            "M_Bundle/m_bundle:19.99:1_6000,3_3,4_3,5_3,6_21600000|" +
            "L_Bundle/l_bundle:49.99:1_20000,3_9,4_9,5_9,6_86400000|" +
            "XL_Bundle/xl_bundle:99.99:1_50000,3_20,4_20,5_20,6_172800000";
    }
}