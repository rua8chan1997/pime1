namespace Game.Gameplay.Item.Specific.Hidden
{
    using DG.Tweening;
    using UnityEngine;

    public class HiddenItemView : BaseItemView
    {
        [SerializeField] private SpriteRenderer _hiddenSprite;
        [SerializeField] private float          _delay = 1f;
        
        private Sequence _seq;
        private bool     _isShow = false;

        public override void Init()
        {
            _seq?.Kill();
            _isShow = false;
            _hiddenSprite.gameObject.SetActive(true);
            _hiddenSprite.color = new Color(_hiddenSprite.color.r, _hiddenSprite.color.g, _hiddenSprite.color.b, 1f);
            SpriteRenderer.gameObject.SetActive(false);
        }

        public override void OnDispose()
        {
            base.OnDispose();
            _isShow = false;
            _seq?.Kill();
            _hiddenSprite.gameObject.SetActive(true);
            _hiddenSprite.color = new Color(_hiddenSprite.color.r, _hiddenSprite.color.g, _hiddenSprite.color.b, 1f);
            SpriteRenderer.gameObject.SetActive(false);
        }

        public void Show()
        {
            if (_isShow) return;
            _isShow = true;
            _seq?.Kill();
            
            var hiddenColor = _hiddenSprite.color;
            hiddenColor.a = 1;
            _hiddenSprite.color = hiddenColor;
            
            SpriteRenderer.gameObject.SetActive(true);
            var spriteColor = SpriteRenderer.color;
            spriteColor.a = 0;
            SpriteRenderer.color = spriteColor;
            
            _seq = DOTween.Sequence();
            _seq.Insert(_delay, _hiddenSprite.DOFade(0, 0.5f));
            _seq.Insert(_delay, SpriteRenderer.DOFade(1, 0.5f));
            _seq.OnComplete(() => { _hiddenSprite.gameObject.SetActive(false); });
        }
    }
}