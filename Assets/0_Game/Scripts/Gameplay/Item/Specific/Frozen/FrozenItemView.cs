namespace Game.Gameplay.Item.Specific.Frozen
{
    using System;
    using UnityEngine;

    public class FrozenItemView : BaseItemView
    {
        [SerializeField] private SpriteRenderer _frozen;

        [SerializeField] private Sprite _frozen1;
        [SerializeField] private Sprite _frozen2;
        [SerializeField] private Sprite _frozen3;
        
        private bool _isMelted = false;
        
        public override void Init()
        {
            base.Init();
            _frozen.gameObject.SetActive(true);
            _frozen.transform.localScale = Vector3.one;
            _isMelted = false;
            OnProcess(3);
        }

        public void OnProcess(int remaining)
        {
            _frozen.gameObject.SetActive(true);
            if (remaining == 3)
            {
                _frozen.sprite = _frozen3;
            }
            else if (remaining == 2)
            {
                _frozen.sprite = _frozen2;
            }
            else if (remaining == 1)
            {
                _frozen.sprite = _frozen1;
            }
            else
            {
                _frozen.gameObject.SetActive(false);
            }
        }

        public void MeltComplete(Action onComplete)
        {
            _frozen.gameObject.SetActive(false);
            _isMelted = true;
            onComplete?.Invoke();
        }

        public override void PlayGrillFxComplete()
        {
            if (!_isMelted) return;
            base.PlayGrillFxComplete();
        }

        public override void PrepareForPooling()
        {
            base.PrepareForPooling();
            _isMelted = false;
            _frozen.gameObject.SetActive(true);
            _frozen.transform.localScale = Vector3.one;
        }
    }
}