using UnityEngine;
using DG.Tweening;
using System.Linq;
namespace Hole_Master_3.Scripts.Bubble
{
    public class BubbleRewardController : MonoBehaviour
    {
        [SerializeField] private BubbleRewardUI bubbleRewardUi;
        [SerializeField] private Vector2 offset = new Vector2(0, 50f);
        private ShowType _showType = ShowType.Hiding;
        private BubbleRewardInfo bubbleRewardInfo;
        private Sequence _viewSeq;
        private Transform _target;
        private void Awake()
        {
            bubbleRewardInfo = BubbleInfoLoader.Info;
        }
        private void OnEnable()
        {
            bubbleRewardUi.CanvasGroup.alpha = 0f;
        }
        private void OnDisable()
        {
            _viewSeq?.Kill();
        }
        public void ViewReward(Transform target, BubbleRewardData data)
        {
            if (_showType == ShowType.Showing && target == _target)
            {
                UnViewReward();
                return;
            }
            
            _showType = ShowType.Showing;
            _target = target;
            
            var localPos = transform.InverseTransformPoint(target.position);
            BubbleInfo bubbleInfo = GetBubbleInfoForPosition(target.position);

            var offsetPosition = offset;
            if (bubbleInfo == bubbleRewardInfo.topLeftInfo || bubbleInfo == bubbleRewardInfo.topRightInfo)
            {
                offsetPosition.y = -offset.y;
            }
            else
            {
                offsetPosition.y = offset.y;
            }
            bubbleRewardUi.RectTransform.anchoredPosition = new Vector2(localPos.x + offsetPosition.x, localPos.y + offsetPosition.y);
            
            bubbleRewardUi.Init(data, bubbleInfo);

            bubbleRewardUi.CanvasGroup.alpha = 0f;
            bubbleRewardUi.RectTransform.localScale = Vector3.zero;

            _viewSeq?.Kill();
            _viewSeq = DOTween.Sequence();
            _viewSeq
                .Insert(0, bubbleRewardUi.CanvasGroup.DOFade(1f, 0.15f).SetEase(Ease.OutBack))
                .Insert(0, bubbleRewardUi.RectTransform.DOScale(1f, 0.15f).SetEase(Ease.OutBack))
                .OnComplete(() => 
                {
                    bubbleRewardUi.CanvasGroup.alpha = 1f;
                    bubbleRewardUi.RectTransform.localScale = Vector3.one;
                })
                .SetUpdate(true)
                .SetAutoKill(true);
        }
        public void UnViewReward()
        {
            if (_showType == ShowType.Hiding) return;
            _showType = ShowType.Hiding;
            _target = null;
            _viewSeq?.Kill();
            _viewSeq = DOTween.Sequence();
            _viewSeq
                .Insert(0, bubbleRewardUi.RectTransform.DOScale(0f, 0.15f).SetEase(Ease.InBack))
                .Insert(0, bubbleRewardUi.CanvasGroup.DOFade(0f, 0.15f).SetEase(Ease.InBack))
                .OnComplete(() => 
                {
                    bubbleRewardUi.CanvasGroup.alpha = 0f;
                    bubbleRewardUi.RectTransform.localScale = Vector3.zero;
                })
                .SetUpdate(true)
                .SetAutoKill(true);
        }
        private BubbleInfo GetBubbleInfoForPosition(Vector3 worldPosition)
        {
            Vector2 viewportPosition = UnityEngine.Camera.allCameras.FirstOrDefault(cam => cam.CompareTag("UICamera")).WorldToViewportPoint(worldPosition);
            
            bool isLeft = viewportPosition.x < 0.5f;
            bool isTop = viewportPosition.y > 0.5f;
            
            if (isTop && isLeft)
            {
                return bubbleRewardInfo.topLeftInfo;
            }
            else if (isTop && !isLeft)
            {
                return bubbleRewardInfo.topRightInfo;
            }
            else if (!isTop && isLeft)
            {
                return bubbleRewardInfo.bottomLeftInfo;
            }
            else
            {
                return bubbleRewardInfo.bottomRightInfo;
            }
        }

        public enum ShowType
        {
            Showing = 1,
            Hiding = 2,
        }
    }
}