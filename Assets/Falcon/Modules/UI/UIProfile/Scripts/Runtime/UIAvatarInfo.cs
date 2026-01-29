using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UIAvatarInfo : MonoBehaviour
    {
        public UIPrefabProfileCustomize avatar;
        public UIPrefabProfileCustomize frame;
        public UIPrefabProfileCustomize badge;
        public GameObject onlineGo;
        public List<Button> btnEdits;
        public RectTransform iconEdit;
    }
}