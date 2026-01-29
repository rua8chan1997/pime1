/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-17
*/


namespace Falcon.Modules.UI.Reward.Runtime
{
    public class UIRewardEntrySpawnItem : UIRewardEntryItem
    {
        public override void SetItemData((string id, long value) data)
        {
            var id = data.id;
            var value = data.value;

            icon.SetNativeSize();

            if (id.Contains(prefixRewardTime))
            {
                txtValue.SetText(UIReward.FormatDurationFromMilliseconds(value));
            }
            else
            {
                switch (id)
                {
                    case "gold":
                        txtValue.SetText($"{value}");
                        break;
                    default:
                        txtValue.SetText($"x{value}");
                        break;
                }
            }

            //Cache
            c_ID = id;
        }
    }
}
