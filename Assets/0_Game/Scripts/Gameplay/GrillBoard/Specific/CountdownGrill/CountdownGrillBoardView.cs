namespace Game.Gameplay.GrillBoard
{
    using DG.Tweening;
    using Game.Gameplay.Item;
    using TMPro;
    using UnityEngine;

    public class CountdownGrillBoardView : LayeredGrillBoardView
    {
        [SerializeField] private SpriteRenderer _grillLid;
        [SerializeField] private TMP_Text _countText;
        [SerializeField] private GameObject _waitDishPrefab;
        [SerializeField] private Transform _waitDishParent;
        private const float LAYER_Y_OFFSET = 0.05f;

        private Sequence _seq;

        protected override GameObject WaitDishPrefab => _waitDishPrefab;
        protected override Transform WaitDishParent => _waitDishParent;
        protected override float LayerYOffset => LAYER_Y_OFFSET;

        public void Init(int total)
        {
            _grillLid.gameObject.SetActive(true);
            var color = _grillLid.color;
            color.a = 1;
            _grillLid.color = color;
            _grillLid.transform.localScale = new Vector3(1, 1, 1);
            OnProcess(total);
        }

        public void Show()
        {
            _seq = DOTween.Sequence();
            _seq.Insert(0.2f, _grillLid.transform.DOScale(1.3f, 0.5f));
            _seq.Insert(0.2f, _grillLid.DOFade(0, 0.5f));
            _seq.OnComplete(() =>
            {
                _grillLid.gameObject.SetActive(false);
            });
        }

        public void OnProcess(int remaining)
        {
            _countText.text = remaining.ToString();
            if (remaining <= 0)
            {
                _countText.gameObject.SetActive(false);
            }
        }

        public override void Reset()
        {
            base.Reset();
            _seq?.Kill();

            _grillLid.gameObject.SetActive(true);
            _grillLid.transform.localScale = Vector3.one;
            _grillLid.color = new Color(_grillLid.color.r, _grillLid.color.g, _grillLid.color.b, 1f);

            _countText.gameObject.SetActive(true);
        }
    }
}