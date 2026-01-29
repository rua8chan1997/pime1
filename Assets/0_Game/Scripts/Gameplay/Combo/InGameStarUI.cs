using Game.Manager;

namespace Game.Gameplay.Combo
{
    using System;
    using System.Collections;
    using Falcon.Helpers.EventBus;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;
    using DG.Tweening;
     
    using Random = UnityEngine.Random;

    [Serializable]
    public class StarAnimationData
    {
        [Header("Spawn Config")]
        public int maxStars = 10;

        [Header("Animation Duration")]
        public float spawnDuration = 0.2f;
        public float idleDuration = 0.1f;
        public float flyDuration = 0.75f;
        public float delayBetweenStars = 0.05f;

        [Header("Spawn Animation")]
        public AnimationCurve spawnScaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Movement Config")]
        public AnimationCurve flyAnimCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        public Vector2 bezierControlA = new Vector2(0f, 0.5f);
        public Vector2 bezierControlB = new Vector2(-0.1f, 0f);

        [Header("Random Spawn Range")]
        public Vector2 randomRangeMin = new Vector2(-50f, -50f);
        public Vector2 randomRangeMax = new Vector2(50f, 50f);

        [Header("Fade Out")]
        public float fadeOutDistance = 120f;
    }

    [Serializable]
    public class StarTestConfig
    {
        public int testStarCount = 10;
    }

    public class InGameStarUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _startText;
        [SerializeField] private Image _startImage;
        [SerializeField] private Transform _startPanel;
        [SerializeField] private Transform _starParent;
        [SerializeField] private DesFx desFx;
        [SerializeField] private GameObject _star;

        [SerializeField] private StarAnimationData animationData;
        [SerializeField] private StarTestConfig testConfig;
        [SerializeField] private SoundPool soundPool;
        [SerializeField] private AudioClip starCollectSound;

        private Transform _cachedStartImageTransform;

        private void Awake()
        {
            _cachedStartImageTransform = _startImage.transform;
        }

        private void OnEnable()
        {
            //GameEvent<(string id, Transform item)>.Register(Const.EVENT_ON_ITEM_MOVE_COMPLETE, OnItemMoveComplete, this);
        }

        private void OnDisable()
        {
            //GameEvent<(string id, Transform item)>.Unregister(Const.EVENT_ON_ITEM_MOVE_COMPLETE, OnItemMoveComplete, this);
        }

        public void Init()
        {
            _startText.text = "0";
        }

        public void CreateStar(int count, Vector3 position)
        {
            var clampedCount = Mathf.Min(count, animationData.maxStars);
            StartCoroutine(SpawnStarsCoroutine(clampedCount, position));
        }

        private void TestSpawnStars()
        {
            CreateStar(testConfig.testStarCount, Vector3.zero);
        }

        private IEnumerator SpawnStarsCoroutine(int count, Vector3 startPos)
        {
            for (var i = 0; i < count; i++)
            {
                SpawnAndMoveStar(startPos);

                if (i < count - 1)
                {
                    yield return new WaitForSeconds(animationData.delayBetweenStars);
                }
            }
        }

        private void SpawnAndMoveStar(Vector3 startPos)
        {
            var randomOffset = new Vector3(
                Random.Range(animationData.randomRangeMin.x, animationData.randomRangeMax.x),
                Random.Range(animationData.randomRangeMin.y, animationData.randomRangeMax.y),
                0f
            );

            var spawnPosition = startPos + randomOffset;

            var starInstance = GameManagerLucNN.ins.Rent(_star, spawnPosition, Quaternion.identity, _starParent);
            var starTransform = starInstance.transform;
            var canvasGroup = starInstance.GetComponent<CanvasGroup>();

            if (canvasGroup == null)
            {
                canvasGroup = starInstance.AddComponent<CanvasGroup>();
            }

            canvasGroup.alpha = 1f;
            starTransform.GetChild(0).localScale = Vector3.zero;

            var sequence = DOTween.Sequence();
            sequence.Append(starTransform.GetChild(0).DOScale(Vector3.one, animationData.spawnDuration).SetEase(animationData.spawnScaleCurve));
            sequence.AppendInterval(animationData.idleDuration);
            sequence.Append(CreateFlyAnimation(starTransform, canvasGroup));
        }

        private Tween CreateFlyAnimation(Transform starTransform, CanvasGroup canvasGroup)
        {
            var elapsed = 0f;
            var startPos = starTransform.localPosition;

            return DOTween.To(() => elapsed, x => elapsed = x, 1f, animationData.flyDuration)
                .SetEase(animationData.flyAnimCurve)
                .OnUpdate(() =>
                {
                    if (starTransform == null || _cachedStartImageTransform == null) return;

                    var endPos = starTransform.parent.InverseTransformPoint(_cachedStartImageTransform.position);
                    var direction = endPos - startPos;

                    var control1 = startPos + new Vector3(direction.x * animationData.bezierControlA.x, direction.y * animationData.bezierControlA.y, 0f);
                    var control2 = endPos + new Vector3(direction.x * animationData.bezierControlB.x, direction.y * animationData.bezierControlB.y, 0f);

                    var newPos = BezierCubic(startPos, control1, control2, endPos, elapsed);
                    starTransform.localPosition = newPos;

                    var distance = Vector3.Distance(newPos, endPos);
                    if (distance < animationData.fadeOutDistance)
                    {
                        var t = Mathf.InverseLerp(0f, animationData.fadeOutDistance, distance);
                        canvasGroup.alpha = t;
                    }
                    else
                    {
                        canvasGroup.alpha = 1f;
                    }
                })
                .OnComplete(() => OnStarMoveComplete(starTransform));
        }

        private Vector3 BezierCubic(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            var u = 1f - t;
            var tt = t * t;
            var uu = u * u;
            var uuu = uu * u;
            var ttt = tt * t;

            return uuu * p0 + 3f * uu * t * p1 + 3f * u * tt * p2 + ttt * p3;
        }

        private void OnStarMoveComplete(Transform starTransform)
        {
            GameManagerLucNN.ins.Return(starTransform.gameObject);
            OnItemMoveComplete(("star", starTransform));
        }

        private void OnItemMoveComplete((string id, Transform item) data)
        {
            if (data.id != "star") return;

            //_count++;
            soundPool.PlaySound(starCollectSound);
            _startText.text = InGameManager.Instance.StarCollected.ToString();
            OnReceiveAnim();
        }

        private bool _isAnimating = false;

        private void OnReceiveAnim()
        {
            GameManagerLucNN.ins.Rent(desFx.gameObject, _cachedStartImageTransform.position, Quaternion.identity, this.transform);
            if (_isAnimating) return;
            _isAnimating = true;
            _cachedStartImageTransform.DOKill();
            _cachedStartImageTransform.DOScale(1.2f, 0.1f).SetEase(Ease.InOutSine).SetLoops(2, LoopType.Yoyo)
                .OnComplete(() =>
                {
                    _isAnimating = false;
                });
        }
    }
}