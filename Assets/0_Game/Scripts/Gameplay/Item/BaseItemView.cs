namespace Game.Gameplay.Item
{
    using System;
    using DG.Tweening;
    using Game.Gameplay.Utilities;
    using UnityEngine;
    using UnityEngine.EventSystems;

    public class BaseItemView : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Material       _normalMaterial;
        [SerializeField] private Material       _selectedMaterial;
        [SerializeField] private GameObject     _smokeFx;

        private OnSkeletonAnimationComplete _grillFx;

        public SpriteRenderer           SpriteRenderer => _spriteRenderer;
        public Vector3                  PivotPosition  { get; set; }
        public Action<PointerEventData> onBeginDrag;
        public Action<PointerEventData> onDrag;
        public Action<PointerEventData> onEndDrag;
        public Action<PointerEventData> onPointerDown;
        public Action<Collider2D>       onTriggerEnter;
        public Action<Collider2D>       onTriggerExit;

        public  bool IsReceiving { get; set; }
        public  bool IsCollected { get; set; }
        private bool _isSelected;
        private bool _isFocused;
        private int  _focusedLayerOrder;

        private void Awake()
        {
            if (_spriteRenderer == null)
            {
                _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }
        }

        public virtual void Init()
        {
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = new Color(1, 1, 1, 1);
                if (_normalMaterial != null)
                {
                    _spriteRenderer.sharedMaterial = _normalMaterial;
                }
            }

            _isSelected = false;
            _isFocused  = false;
            IsCollected = false;
        }

        public void SetOrderLayer(int orderInLayer)
        {
            _spriteRenderer.sortingOrder = orderInLayer;
            _cachedLayer                 = orderInLayer;
        }

        public void HintShake()
        {
            var seq = DOTween.Sequence();
            seq.Insert(0, this.transform.DOLocalMoveX(this.transform.localPosition.x + 0.05f, 0.1f).SetEase(Ease.InOutSine).SetLoops(2, LoopType.Yoyo));
            seq.Insert(0.1f, this.transform.DOLocalMoveX(this.transform.localPosition.x - 0.05f, 0.1f).SetEase(Ease.InOutSine).SetLoops(2, LoopType.Yoyo));
            seq.SetLoops(3, LoopType.Restart);
            seq.OnComplete(() => { this.transform.DOLocalMoveX(0, 0.1f).SetEase(Ease.InOutSine); });
        }

        public virtual void OnDispose()
        {
            onBeginDrag    = null;
            onDrag         = null;
            onEndDrag      = null;
            onPointerDown  = null;
            onTriggerEnter = null;
            onTriggerExit  = null;
            IsCollected    = false;
        }

        public virtual void PrepareForPooling()
        {
            transform.DOKill(true);
            IsReceiving = false;
            _isSelected = false;
            _isFocused  = false;
            if (_spriteRenderer != null && _normalMaterial != null)
            {
                _spriteRenderer.sharedMaterial = _normalMaterial;
            }

            transform.localScale    = Vector3.one;
            transform.localRotation = Quaternion.identity;
            _spriteRenderer.SetLayer(LayerHelper.ITEM_LAYER);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsReceiving) return;
            if (IsCollected) return;
            onPointerDown?.Invoke(eventData);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (IsReceiving) return;
            if (IsCollected) return;
            onBeginDrag?.Invoke(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (IsReceiving) return;
            if (IsCollected) return;
            onDrag?.Invoke(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (IsReceiving) return;
            if (IsCollected) return;
            onEndDrag?.Invoke(eventData);
        }

        public Tween MoveItem(Vector3 targetPosition, float duration = 0.1f) { return this.transform.DOMove(targetPosition, duration); }

        public void OnCollected() { _spriteRenderer.SetLayer(LayerHelper.COLLECTED_ITEM_LAYER); }

        public void OnTriggerEnter2D(Collider2D other) { onTriggerEnter?.Invoke(other); }

        public void OnTriggerExit2D(Collider2D other) { onTriggerExit?.Invoke(other); }

        public void SetSelectedVisual(bool isSelected)
        {
            if (isSelected)
            {
                if (_isSelected)
                {
                    return;
                }
                Debug.Log("Item_Selected");

                //AudioManager.Instance.PlaySound(AudioManager.SoundName.Item_Selected);
                
                _isSelected = true;
                if (_spriteRenderer != null && _selectedMaterial != null)
                {
                    _spriteRenderer.sharedMaterial = _selectedMaterial;
                }

                this.transform.DOScale(1.2f, 0.1f);

                if (_isFocused)
                {
                    _spriteRenderer.SetLayer(LayerHelper.ITEM_HIGHLIGHT, Mathf.Max(_focusedLayerOrder, 30));
                }
                else
                {
                    _spriteRenderer.SetLayer(LayerHelper.COLLECTED_ITEM_LAYER);
                }
            }
            else
            {
                _isSelected = false;
                if (_spriteRenderer != null && _normalMaterial != null)
                {
                    _spriteRenderer.sharedMaterial = _normalMaterial;
                }

                if (IsReceiving)
                {
                    return;
                }

                this.transform.DOScale(1f, 0.1f);

                if (_isFocused)
                {
                    _spriteRenderer.SetLayer(LayerHelper.ITEM_HIGHLIGHT, _focusedLayerOrder);
                }
                else
                {
                    _spriteRenderer.SetLayer(LayerHelper.ITEM_LAYER, _cachedLayer);
                }
            }
        }

        public void ResetLayer()
        {
            if (_isFocused)
            {
                _spriteRenderer.SetLayer(LayerHelper.ITEM_HIGHLIGHT, _focusedLayerOrder);
            }
            else
            {
                _spriteRenderer.SetLayer(LayerHelper.ITEM_LAYER, _cachedLayer);
            }
        }

        public virtual void PlayGrillFxComplete()
        {
            if (_smokeFx != null)
            {
                _grillFx                      = GameManagerLucNN.ins.Rent(_smokeFx, this.transform.position - Vector3.up * 0.5f, Quaternion.identity).GetComponent<OnSkeletonAnimationComplete>();
                _grillFx.transform.localScale = Vector3.one;
                _grillFx.transform.rotation   = Quaternion.Euler(0, 0, 0);
                _grillFx?.PlayAnimation();
            }
            Debug.Log("Place_Item");

            //AudioManager.Instance.PlaySound(AudioManager.SoundName.Place_Item, true, true);
        }

        private int _cachedLayer;

        public void FocusToThis()
        {
            if (_isFocused) return;
            _isFocused         = true;
            _cachedLayer       = _spriteRenderer.sortingOrder;
            _focusedLayerOrder = 30;
            _spriteRenderer.SetLayer(LayerHelper.ITEM_HIGHLIGHT, 30);
        }

        public void UnFocus()
        {
            if (!_isFocused) return;
            _isFocused = false;
            if (!_isSelected)
            {
                _spriteRenderer.SetLayer(LayerHelper.ITEM_LAYER, _cachedLayer);
            }
        }

        public bool IsFocused => _isFocused;
    }
}