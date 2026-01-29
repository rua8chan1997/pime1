
using Game.Scripts.Level;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelButtonUIController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button playButton;
    [SerializeField] private TextMeshProUGUI levelTmp;
    [SerializeField] private GameObject normalObject, hardObject, superHardObject;
    [SerializeField] private Color normalColor, hardColor, superHardColor;

    public Button Button => playButton;

    public void RefreshUI(int level)
    {
        // TODO: Get levelType by level
        LevelType levelType = LevelType.Normal;
        if (level % 10 == 0)
            levelType = LevelType.SuperHard;
        else if (level % 5 == 0)
            levelType = LevelType.Hard;

        if (levelTmp != null)
        {
            levelTmp.text = $"Level {level.ToString()}";
            switch (levelType)
            {
                case LevelType.SuperHard:
                    levelTmp.color = superHardColor;
                    break;
                case LevelType.Hard:
                    levelTmp.color = hardColor;
                    break;
                default:
                    levelTmp.color = normalColor;
                    break;
            }
        }

        normalObject.SetActive(levelType == LevelType.Normal);
        hardObject.SetActive(levelType == LevelType.Hard);
        superHardObject.SetActive(levelType == LevelType.SuperHard);
    }
}
