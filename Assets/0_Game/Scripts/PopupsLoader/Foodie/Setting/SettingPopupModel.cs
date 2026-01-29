namespace Game.Popup.Setting
{
    public class SettingPopupModel
    {
        public bool IsInGame { get; set; }

        public SettingPopupModel(bool isInGame)
        {
            IsInGame = isInGame;
        }
    }
}