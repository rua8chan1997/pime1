/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-11
*/

using DG.Tweening;
 
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Helpers.UI
{
    public class UIButtonExtension : UISelectableExtension
    {
        public float ratioOffsetX = 0.95f;

        public float ratioOffsetY = 0.95f;

        private void Scale()
        {
            transform.localScale = new Vector3(ratioOffsetX, ratioOffsetY, 1);
        }
        private void Restore()
        {
            transform.localScale = Vector3.one;
        }

        [HideInInspector]
        public RectTransform rectTransform;

        [HideInInspector]
        public Button button;

        private bool isPress = false;
        private Tween _tween;

        protected virtual void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            button = GetComponent<Button>();

            OnButtonPress.AddListener(x =>
            {
                if (button != null && button.interactable)
                {
                    if (isPress)
                    {
                        return;
                    }

                    if (_tween != null && _tween.IsActive())
                    {
                        _tween.Complete();
                    }

                    var scale = transform.localScale;
                    //_tween = transform.DOScale(new Vector3(scale.x * ratioOffsetX, scale.y * ratioOffsetY, 1), 0.1f).From(scale);
                    isPress = true;
                }
            });

            OnButtonRelease.AddListener(x =>
            {
                if (button != null && button.interactable)
                {
                    if (_tween != null && _tween.IsActive())
                    {
                        _tween.Complete();
                    }
                    if (!isPress)
                    {
                        return;
                    }
                    var scale = transform.localScale;

                    //_tween = transform.DOScale(new Vector3(scale.x / ratioOffsetX, scale.y / ratioOffsetY, 1), 0.1f).From(scale);
                    isPress = false;
                } 
            });
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }

        private void OnEnable()
        {
            transform.DOKill(true);
            CheckReset();
        }

        private void OnDisable()
        {
            transform.DOKill(true);
            CheckReset();
        }

        private void CheckReset()
        {
            if (isPress)
            {
                isPress = false;
                var scale = transform.localScale;
                transform.localScale = new Vector3(scale.x / ratioOffsetX, scale.y / ratioOffsetY, 1);
            }
        }
    }
}
