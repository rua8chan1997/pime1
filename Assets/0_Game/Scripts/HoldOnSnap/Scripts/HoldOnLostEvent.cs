using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class HoldOnLostEvent : HoldOnItemBase
{
    [SerializeField] private int                     maxColumn = 2;
    [SerializeField] private FlexibleGridLayoutGroup gridLayoutGroup;
    [SerializeField] private List<GameObject>        icons;
    [SerializeField] private List<TextMeshProUGUI>   amountTmps;

    private         List<GameObject> _iconList = new List<GameObject>();
    public override string           LoseReason { get; set; } = "";

    private static List<Func<bool>> LostConditions => new List<Func<bool>>
    {
        // () => TreasureHuntController.IsLostScoreIfLoseLevel(),
    };

    private static List<Func<int>> LostAmount => new List<Func<int>>
    {
        // () => TreasureHuntController.ScoreAfterWin, //Star Amount
    };

    public override bool CanHold() { return LostConditions.Any(condition => condition()); }
    private void OnEnable()
    {
        _iconList = new List<GameObject>();
        int numOfLost = 0;
        if (CanHold() && icons != null && amountTmps != null)
        {
            for (int i = 0; i < LostConditions.Count && i < LostAmount.Count && i < icons.Count && i < amountTmps.Count; i++)
            {
                if (LostConditions[i]())
                {
                    ++numOfLost;
                    _iconList.Add(icons[i]);
                }

                if (icons[i] != null) icons[i].SetActive(LostConditions[i]());
                if (amountTmps[i] != null) amountTmps[i].text = LostAmount[i]().ToString();
            }

            if (gridLayoutGroup != null)
            {
                if (numOfLost < maxColumn)
                {
                    gridLayoutGroup.cellSize        = new Vector2(192, 192);
                    gridLayoutGroup.constraintCount = 1;
                }
                else
                {
                    gridLayoutGroup.cellSize        = new Vector2(100, 100);
                    gridLayoutGroup.constraintCount = 2;
                }
            }
        }
    }
}