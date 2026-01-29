namespace Game.Manager.GameplayUI
{
    using Game.Gameplay.Utilities;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class CooldownClock : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Color _normalColor;
        [SerializeField] private Color _warningColor;
        [SerializeField] private float _warningThreshold = 30f;


        public void InitTimer(float remainingSeconds)
        {
            if(remainingSeconds <= _warningThreshold){
                _text.color = _warningColor;
            }
            else{
                _text.color = _normalColor;
            }
            _text.text = TimeHelper.FormatTime(remainingSeconds);
        }
        
        public void UpdateTextTimer(float remainingSeconds)
        {
            if(remainingSeconds <= _warningThreshold){
                _text.color = _warningColor;
            }
            else{
                _text.color = _normalColor;
            }
            _text.text = TimeHelper.FormatTime(remainingSeconds);
        }
    }
}