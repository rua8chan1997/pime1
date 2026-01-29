namespace Game
{
    using DG.Tweening;
    using UnityEngine;
    using UnityEngine.UI;

    public class BoosterUI : MonoBehaviour, IBoosterAnimatable
    {
        [SerializeField] private Transform startTransform;
        [Space(10)]
        [SerializeField] private Vector2 controlA;
        [SerializeField] private Vector2 controlB;
        [Space(10)]
        [SerializeField] private Vector2 controlAOffset;
        [SerializeField] private Vector2 controlBOffset;
        [Space(10)]
        [SerializeField] private Image _image;
        [SerializeField] private Transform _trans;
        [SerializeField] private Animator _animator;
        [SerializeField] private ParticleSystem _blinkFx, _glowFx;
        [SerializeField] private BoosterAnimationConfig animationConfig;
        
        private static readonly int UsingHash = Animator.StringToHash("Using");
        private Sequence _sequence;

        public GameObject GameObject => gameObject;
        //public Transform StartTransform => startTransform;

        private void Awake()
        {
            if (_trans == null)
                _trans = transform;
        }

        public Sequence ShowAnimation()
        {
            _trans.localScale = Vector3.zero;
            _trans.rotation = Quaternion.identity;
            _image.color = new Color(1, 1, 1, 0);
            _glowFx.gameObject.SetActive(false);
            
            _sequence?.Kill();
            _sequence = DOTween.Sequence();

            if (startTransform != null)
            {
                Vector3 startPos = transform.parent.InverseTransformPoint(startTransform.position);
                Vector3 endPos = Vector3.zero;
                var dir = endPos - startPos;
                var path = new Vector3[]
                {
                    endPos,
                    startPos + new Vector3(dir.x * controlA.x + controlAOffset.x, dir.y * controlA.y + controlAOffset.y),
                    endPos + new Vector3(dir.x * controlB.x + controlBOffset.x, dir.y * controlB.y + controlBOffset.y)
                };
                this.transform.localPosition = startPos;
            }
            
            _sequence.Insert(0, _trans.DOScale(animationConfig.scaleValue, animationConfig.showDuration).SetEase(Ease.OutBack));
            _sequence.Insert(0, _image.DOFade(1, animationConfig.showDuration).SetEase(Ease.OutBack));
            _sequence.OnComplete(() =>
            {
                _glowFx.gameObject.SetActive(true);
            });
            
            return _sequence;
        }

        public Sequence UseAnimation()
        {
            _image.color = Color.white;

            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            _sequence.InsertCallback(0, () => _animator.Play(UsingHash));
            _sequence.InsertCallback(animationConfig.blinkFxDelay, () =>
            {
                _blinkFx.Play();
                Debug.Log("audio1");
                //AudioManager.Instance.PlaySound(soundName);
            });
            _sequence.Append(_trans.DOScale(animationConfig.scaleValue, animationConfig.useDuration).SetEase(Ease.OutBack));

            return _sequence;
        }

        public Sequence HideAnimation()
        {
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            _trans.DOKill();
            _sequence.Insert(0, _trans.DOScale(Vector3.zero, animationConfig.hideDuration).SetEase(Ease.InBack));
            return _sequence;
        }
    }
}