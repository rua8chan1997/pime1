
/*
 * Author:     VietHQ
 * Email:      viethq@falcongames.com
 * Company:    Falcon Games
 * Date:       2025-06-06
 * Description: 
 */

using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace Falcon.Modules.Lives.Runtime
{
    public class CountdownTmpBasic : MonoBehaviour
    {
        public TextMeshProUGUI timeTMP;
        double _timeSecondNow = 0;
        public double TimeSecondNow { get => _timeSecondNow; set => _timeSecondNow = value; }

        public Action onAutoCompleteAction = null;

        public void InitTimeAndAutoCountdown(double timeSecond)
        {
            this.TimeSecondNow = timeSecond + 0.2f;
            if (_iECountdownCo != null)
                StopCoroutine(_iECountdownCo);
            if (this.gameObject.activeInHierarchy == true)
            {
                _iECountdownCo = StartCoroutine(IECountdown());
            }
        }

        public void InitTimeOnly(long timeSecond)
        {
            this.TimeSecondNow = timeSecond;
            SetTimeTMP(timeSecond);
        }
        public void ResetAndStop()
        {
            if (_iECountdownCo != null)
                StopCoroutine(_iECountdownCo);
            this.TimeSecondNow = 0;
        }

        Coroutine _iECountdownCo = null;
        IEnumerator IECountdown()
        {
            double floored = Math.Floor(TimeSecondNow);
            double roundedOffPart = TimeSecondNow - floored;
            if (roundedOffPart > 0.4f)
                SetTimeTMP((long)Math.Ceiling(TimeSecondNow));
            else
                SetTimeTMP((long)floored);

            if (Math.Abs(TimeSecondNow - 0) < 0.01f)
            {
                TimeSecondNow = 0f;
                onAutoCompleteAction?.Invoke();
                yield break;
            }

            if (roundedOffPart > 0)
            {
                yield return new WaitForSecondsRealtime((float)roundedOffPart);
                TimeSecondNow = floored;
            }
            else 
            {
                yield return new WaitForSecondsRealtime(1f);
                TimeSecondNow = floored - 1;
            }

            if (TimeSecondNow >= 0)
                _iECountdownCo = StartCoroutine(IECountdown());
            else
                TimeSecondNow = 0;
        }

        public virtual void SetTimeTMP(long timeSecond, string formatTimer = "{0}{1}{2}{3}")
        {
            if (timeSecond < 0)
            {
                timeSecond = 0;
            }
            var seconds = (int)(timeSecond % 60);
            var minutes = (int)(timeSecond / 60) % 60;
            var hours = (int)(timeSecond / 3600) % 24;
            var days = (int)(timeSecond / (86400));

            if (timeTMP == null) return;

            string GetFormatTime()
            {
                if (days > 0)
                {
                    return string.Format(formatTimer, $"{days}d ", $"{hours}h", string.Empty, string.Empty);
                }

                if (hours > 0)
                {
                    return string.Format(formatTimer, string.Empty, $"{hours}h ", $"{minutes}m", string.Empty);
                }

                return string.Format(formatTimer, string.Empty, string.Empty, $"{minutes:00}:", $"{seconds:00}");
            }
            timeTMP.SetText(GetFormatTime());
        }
    }
}
