/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-07-02
*/

using DG.Tweening;
 
using UnityEngine;

namespace Falcon.Modules.UI.Toast.Runtime
{
    public class UIToastConfig : ScriptableObject
    {
        public float lifetime = 1.5f;

        public float spacingItem = 250f;

        public int maxItemInstance = 3;

        [Header("Tween")]
        public float durationScale = 0.325f;
        public Ease easeScaleIn = Ease.OutBack;
        public Ease easeScaleOut = Ease.InBack;
        public float durationMoveUp = 0.25f;
        public Ease easeMoveUp = Ease.InOutSine;
    }
}
