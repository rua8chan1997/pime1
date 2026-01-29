using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Reward.Runtime
{
    public class UIRewardEntryItem : MonoBehaviour
    {
        public string prefixRewardTime = "unlimited";
        public Image icon;
        public TextMeshProUGUI txtValue;
        public ParticleSystem particle;

        public string c_ID;

        private Sequence _goldAnimationSequence;

        private void OnDestroy()
        {
            _goldAnimationSequence?.Kill();
        }

        public virtual void SetItemData((string id, long value) data)
        {
            _goldAnimationSequence?.Kill();
            
            var id = data.id;
            var value = data.value;
            
            if (particle != null) particle.Stop();
            //icon.SetNativeSize();
            
            if (id.Contains(prefixRewardTime))
            {
                txtValue.SetText($"<color=#94F242>{UIReward.FormatDurationFromMilliseconds(value)}</color>");
            }
            else
            {
                if (id.Contains("Gold"))
                {
                    if (txtValue != null)
                    {
                        txtValue.SetText("0");

                        var tr = txtValue.transform;
                        tr.localScale = Vector3.one;

                        _goldAnimationSequence = DOTween.Sequence();

                        // Scale up khi bắt đầu
                        _goldAnimationSequence.AppendInterval(0.325f);
                        _goldAnimationSequence.Append(tr.DOScale(1.1f, 0.1f).SetEase(Ease.OutBack));

                        // Scale về 1 khi xong
                        _goldAnimationSequence.AppendCallback(() =>
                        {
                            if (particle != null)
                            {
                                particle.Play();
                            }
                        });
                        _goldAnimationSequence.Append(tr.DOScale(1f, 0.12f).SetEase(Ease.OutQuad));
                    }
                }
                else
                {
                    if (txtValue != null)
                    {
                        txtValue.SetText($"x{value}");
                    }
                }
            }

            //Cache
            c_ID = id;
        }
    }
}
