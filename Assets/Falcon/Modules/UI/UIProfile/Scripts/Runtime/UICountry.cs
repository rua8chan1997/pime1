/*
 * Author: namnx
 * Email: namnx@falcongames.com
 * Company: Falcon Games
 * Date: 2025-09-18
 */

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UICountry : MonoBehaviour
    {
        public Image icon;

        public void UpdateUI(string countryCode)
        {
            icon.sprite = Resources.Load<Sprite>(countryCode);
        }
    }
}