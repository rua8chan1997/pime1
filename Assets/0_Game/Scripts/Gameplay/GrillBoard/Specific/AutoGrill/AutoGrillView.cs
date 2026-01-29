namespace Game.Gameplay.GrillBoard
{
    using DG.Tweening;
    using Game.Gameplay.Item;
    using UnityEngine;

    public class AutoGrillView : LayeredGrillBoardView
    {
        [SerializeField] private SpriteRenderer _grillLid;
        [SerializeField] private GameObject _waitDishPrefab;
        [SerializeField] private Transform _waitDishParent;
        private const float LAYER_Y_OFFSET = 0.05f;

        private Sequence _seq;

        protected override GameObject WaitDishPrefab => _waitDishPrefab;
        protected override Transform WaitDishParent => _waitDishParent;
        protected override float LayerYOffset => LAYER_Y_OFFSET;
        private bool _isLidClose;

        public void Init(bool isLidClose)
        {
            _isLidClose = isLidClose;
            if (isLidClose)
            {
                _grillLid.gameObject.SetActive(true);
                var color = _grillLid.color;
                color.a = 1;
                _grillLid.color = color;
                _grillLid.transform.localScale = new Vector3(1, 1, 1);
            }
            else
            {
                _grillLid.gameObject.SetActive(false);
            }
        }

        public void Show()
        {
            _isLidClose = false;
            _seq?.Kill();
            _seq = DOTween.Sequence();
            _seq.Insert(0.2f, _grillLid.transform.DOScale(1.3f, 0.5f));
            _seq.Insert(0.2f, _grillLid.DOFade(0, 0.5f));
            _seq.OnComplete(() => { _grillLid.gameObject.SetActive(false); });
        }

        public void Hide()
        {
            _isLidClose = true;
            _seq?.Kill(true);
            _seq = DOTween.Sequence();
            _seq.Insert(0, _grillLid.transform.DOScale(1, 0.5f));
            _seq.Insert(0, _grillLid.DOFade(1, 0.5f));

            _seq.OnStart(() =>
            {
                var color = _grillLid.color;
                color.a = 0;
                _grillLid.color = color;
                _grillLid.gameObject.SetActive(true);
                _grillLid.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
            });
        }

        public override void Reset()
        {
            base.Reset();
            _seq?.Kill();
            _isLidClose = false;
            _grillLid.gameObject.SetActive(false);
            _grillLid.transform.localScale = Vector3.one;
            _grillLid.color = new Color(_grillLid.color.r, _grillLid.color.g, _grillLid.color.b, 1f);
        }

        public override bool HasAvailableSlot()
        {
            if(_isLidClose) return false;
            return base.HasAvailableSlot();
        }
    }
}