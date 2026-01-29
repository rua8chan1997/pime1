namespace Game.Scripts.Level
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Newtonsoft.Json;
    using UnityEngine;

    public enum MechanicType
    {
        Normal         = 0,
        HiddenItem     = 1,
        UnlockGrill    = 2,
        SingleGrill    = 3,
        AdsGrill       = 4,
        MoveGrill      = 5,
        Pestle         = 6,
        Frozen         = 7,
        CountdownGrill = 8,
        WoodenTray     = 9,
        AutoGrill      = 10,
        Conveyor       = 11,
        DropGrill      = 12,
        AdsSlot        = 1000,
    }

    public enum LevelType
    {
        Easy      = -1,
        Normal    = 0,
        Hard      = 1,
        SuperHard = 2,
    }

    [Serializable]
    public class LevelData
    {
        [JsonProperty("li")] public int       levelIndex;
        [JsonProperty("t")]  public LevelType levelType;

        //init through either row or column
        [JsonProperty("gr")] public List<GrillRowColumn> grillRows; //can be null
        [JsonProperty("gc")] public List<GrillRowColumn> grillColumns; //can be null

        [JsonProperty("w")] public SlotList waitingList;
        [JsonProperty("r")] public SlotList requirementList;

        [JsonProperty("c")] public float cooldown = 300;

        public float GetMaxRow()
        {
            if (grillRows != null && grillRows.Count > 0)
            {
                return grillRows.Count;
            }

            return grillColumns.Aggregate(0f, (current, t) => Mathf.Max(current, t.mechanicData.mechanicType == MechanicType.DropGrill ? 3.5f : t.listGrill.Count));
        }

        public int GetMaxColumn()
        {
            if (grillColumns != null && grillColumns.Count > 0)
            {
                return grillColumns.Count;
            }

            return grillRows.Aggregate(0, (current, t) => Mathf.Max(current, t.listGrill.Count));
        }
    }

    [Serializable]
    public class GrillRowColumn
    {
        [JsonProperty("rc")] public int             rcId;
        [JsonProperty("lg")] public List<GrillData> listGrill;
        [JsonProperty("m")]  public MechanicData    mechanicData;
    }

    [Serializable]
    public class SlotList
    {
        [JsonProperty("ss")] public int            showedSlots;
        [JsonProperty("ls")] public List<SlotData> listSlots;
        [JsonProperty("m")]  public MechanicData   mechanicData;
    }

    [Serializable]
    public class SlotData
    {
        [JsonProperty("s")]  public int          slotId;
        [JsonProperty("ma")] public int          matchItemId; // -1 with waiting slot
        [JsonProperty("m")]  public MechanicData mechanicData;
    }

    [Serializable]
    public class GrillData
    {
        [JsonProperty("g")]  public int            grillId;
        [JsonProperty("p")]  public Vector2Int     position;
        [JsonProperty("l")]  public int            orderInLayer;
        [JsonProperty("m")]  public MechanicData   mechanicData;
        [JsonProperty("li")] public List<ItemData> listItems;
    }

    [Serializable]
    public class ItemData
    {
        [JsonProperty("i")] public int          itemId; //id = -1 means empty item
        [JsonProperty("m")] public MechanicData mechanicData;
    }

    [Serializable]
    public class MechanicData
    {
        [JsonProperty("me")] public MechanicType mechanicType;
        [JsonProperty("r")]  public int          requirement;
    }
}