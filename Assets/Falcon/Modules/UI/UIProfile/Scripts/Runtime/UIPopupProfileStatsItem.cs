/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-07-2
 */

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UIPopupProfileStatsItem : MonoBehaviour
    {
        public Image icon;
        public TextMeshProUGUI txtName;
        public TextMeshProUGUI txtValue;

        public virtual void SetItemData((Sprite icon, string id, int value) data)
        {
            icon.sprite = data.icon;
            icon.SetNativeSize();
            txtName.SetText(data.id);
            txtValue.SetText($"{data.value}");
        }
    }
}