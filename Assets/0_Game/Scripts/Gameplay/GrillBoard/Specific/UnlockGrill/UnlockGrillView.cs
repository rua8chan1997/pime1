namespace Game.Gameplay.GrillBoard
{
    using DG.Tweening;
    using Game.Gameplay.Item;
    using Game.Gameplay.Utilities;
    using TMPro;
    using UnityEngine;

    public class UnlockGrillView : LayeredGrillBoardView
    {
        [SerializeField] private SpriteRenderer _grillLid;
        [SerializeField] private TMP_Text _countText;
        [SerializeField] private SpriteRenderer _requirementItem;
        [SerializeField] private SpriteRenderer _grillTag;
        [SerializeField] private GameObject _waitDishPrefab;
        [SerializeField] private Transform _waitDishParent;

        private Sequence _seq;

        protected override GameObject WaitDishPrefab => _waitDishPrefab;
        protected override Transform WaitDishParent => _waitDishParent;

        public void Init(int requirement)
        {
            int itemId = requirement % 1000;
            int total = requirement / 1000;

            _grillLid.gameObject.SetActive(true);
            var color = _grillLid.color;
            color.a = 1;
            _grillLid.color = color;
            _grillLid.transform.localScale = new Vector3(1, 1, 1);
            _requirementItem.sprite = AssetLoadingManager.GetSprite(itemId);
            OnProcess(total);
        }

        public void Show()
        {
            _seq = DOTween.Sequence();
            _seq.Insert(0, _requirementItem.DOFade(0, 0.5f));
            _seq.Insert(0, _grillTag.DOFade(0, 0.5f));
            _seq.Insert(0, _grillTag.transform.DOLocalMoveY(0.5f, 0.5f));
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
            if (remaining == 1)
            {
                _countText.transform.parent.gameObject.SetActive(false);
            }
        }

        public override void Reset()
        {
            base.Reset();
            _seq?.Kill();
            _seq = null;
            
            _grillLid.transform.DOKill();
            _requirementItem.DOKill();
            _grillTag.transform.DOKill();
            _grillTag.DOKill();
            
            _grillLid.gameObject.SetActive(true);
            var lidColor = _grillLid.color;
            lidColor.a = 1;
            _grillLid.color = lidColor;
            _grillLid.transform.localScale = Vector3.one;
            
            _countText.transform.parent.gameObject.SetActive(true);
            
            var requirementColor = _requirementItem.color;
            requirementColor.a = 1;
            _requirementItem.color = requirementColor;
            
            var tagColor = _grillTag.color;
            tagColor.a = 1;
            _grillTag.color = tagColor;
            _grillTag.transform.localPosition = Vector3.zero;
        }
    }
}