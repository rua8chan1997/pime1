/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-11
*/

using UnityEngine;
using System.Collections;

namespace Falcon.Modules.Core.UI.Runtime
{
    public class UIAnimationLightPopup : UIAnimation
    {
        [Header("Settings")]
        public Transform viewport;  
        
        public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        
        public AnimationCurve scaleShowCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 0f),
            new Keyframe(0.2541534f, 0.7062241f, 2.5f, 2.5f),
            new Keyframe(1f, 0.9947891f, -1.039176f, -1.039176f)
        );
        
        public AnimationCurve scaleHideCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 0f),
            new Keyframe(0.2541534f, 0.7062241f, 2.5f, 2.5f),
            new Keyframe(1f, 0.9947891f, -1.039176f, -1.039176f)
        );

        protected CanvasGroup _canvasGroup;
        private Coroutine _currentAnimation;

        //private static void LogCurve(AnimationCurve curve)
        //{
        //    if (curve == null || curve.keys.Length == 0)
        //    {
        //        Debug.Log("new AnimationCurve()");
        //        return;
        //    }

        //    System.Text.StringBuilder sb = new System.Text.StringBuilder();
        //    sb.AppendLine("new AnimationCurve(");

        //    for (int i = 0; i < curve.keys.Length; i++)
        //    {
        //        var key = curve.keys[i];
        //        sb.Append($"    new Keyframe({key.time}f, {key.value}f, {key.inTangent}f, {key.outTangent}f)");

        //        if (i < curve.keys.Length - 1)
        //            sb.AppendLine(",");
        //        else
        //            sb.AppendLine();
        //    }

        //    sb.Append(")");
        //    Debug.Log(sb.ToString());
        //}

        public override void Init(UIBase parentUIBase)
        {
            //Cache
            _canvasGroup = parentUIBase.canvasGroup;
            if (viewport == null) viewport = parentUIBase.transform.Find("Viewport");
        }

        public override void Show(UIBase parentUIBase)
        {
            if (_currentAnimation != null)
            {
                StopCoroutine(_currentAnimation);
            }
            _currentAnimation = StartCoroutine(ShowAnimation());
        }

        public override void Hide(UIBase parentUIBase)
        {
            if (_currentAnimation != null)
            {
                StopCoroutine(_currentAnimation);
            }
            _currentAnimation = StartCoroutine(HideAnimation());
        }

        private IEnumerator ShowAnimation()
        {
            float elapsed = 0f;
            float fadeDuration = duration * 0.625f;
            
            Vector3 startScale = Vector3.one * 0.75f;
            Vector3 endScale = Vector3.one;

            // Both animations run together
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                
                // Fade animation (shorter duration)
                if (elapsed < fadeDuration)
                {
                    float fadeT = Mathf.Clamp01(elapsed / fadeDuration);
                    float alpha = fadeCurve.Evaluate(fadeT);
                    _canvasGroup.alpha = alpha;
                }
                else
                {
                    _canvasGroup.alpha = 1f;
                }
                
                // Scale animation (full duration)
                if (viewport != null)
                {
                    float scaleT = Mathf.Clamp01(elapsed / duration);
                    float curveValue = scaleShowCurve.Evaluate(scaleT);
                    viewport.localScale = Vector3.LerpUnclamped(startScale, endScale, curveValue);
                }
                
                yield return null;
            }
            
            // Ensure final values
            _canvasGroup.alpha = 1f;
            if (viewport != null)
            {
                viewport.localScale = Vector3.one;
            }

            _currentAnimation = null;
        }

        private IEnumerator HideAnimation()
        {
            float elapsed = 0f;
            Vector3 startScale = Vector3.one;
            Vector3 endScale = Vector3.zero;

            // Both animations run together with same duration
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                // Fade with curve (reversed)
                float fadeValue = fadeCurve.Evaluate(1f - t);
                _canvasGroup.alpha = fadeValue;

                // Scale with curve
                if (viewport != null)
                {
                    float curveValue = scaleHideCurve.Evaluate(1f - t);
                    viewport.localScale = Vector3.LerpUnclamped(startScale, endScale, 1f - curveValue);
                }

                yield return null;
            }

            // Ensure final values
            _canvasGroup.alpha = 0f;
            if (viewport != null)
            {
                viewport.localScale = Vector3.zero;
                viewport.localScale = Vector3.one; // Reset to original scale
            }

            _currentAnimation = null;
        }
    }
}
