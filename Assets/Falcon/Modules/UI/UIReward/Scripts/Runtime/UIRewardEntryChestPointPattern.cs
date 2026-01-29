/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-10-22
*/

using System.Collections.Generic;
 
using UnityEngine;

namespace Falcon.Modules.UI.Reward.Runtime
{
    public class UIRewardEntryChestPointPattern : MonoBehaviour
    {
        public CanvasGroup canvasGroup;
        public List<RectTransform> points;

        [Header("Position Points by Number Reward")]
        public List<Vector3> points_1;
        public List<Vector3> points_2;
        public List<Vector3> points_3;
        public List<Vector3> points_4;
        public List<Vector3> points_5;
        public List<Vector3> points_6;
        public List<Vector3> points_7;
        public List<Vector3> points_8;
        public List<Vector3> points_9;
        public List<Vector3> points_10;
        public List<Vector3> points_11;
        public List<Vector3> points_12;

        public List<RectTransform> Points => points;

        public List<Vector3> GetPositionPoint(int numberReward)
        {
            switch (numberReward)
            {
                case 1:
                    return points_1;
                case 2:
                    return points_2;
                case 3:
                    return points_3;
                case 4:
                    return points_4;
                case 5:
                    return points_5;
                case 6:
                    return points_6;
                case 7:
                    return points_7;
                case 8:
                    return points_8;
                case 9:
                    return points_9;
                case 10:
                    return points_10;
                case 11:
                    return points_11;
                case 12:
                    return points_12;
                default:
                    return new List<Vector3>();
            }
        }

        private void Awake()
        {
            canvasGroup.alpha = 0;
            canvasGroup.blocksRaycasts = false;
        }

        public virtual void LoadPositionPoints(int numberReward)
        {
            if (numberReward < 0) numberReward = 0;

            var listPositionPoints = GetPositionPoint(numberReward);

            for (int i = 0; i < points.Count; i++)
            {
                if (i < listPositionPoints.Count)
                {
                    points[i].gameObject.SetActive(true);
                    points[i].anchoredPosition = listPositionPoints[i];
                }
                else
                {
                    points[i].gameObject.SetActive(false);
                }
            }
        }
    }
}
