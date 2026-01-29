namespace Game.Popup
{
    using System.Collections.Generic;
    using DG.Tweening;
    using Game.Shop;
    using UnityEngine;
    using UnityEngine.UI;

    public class EndGameShop : MonoBehaviour
    {
        [SerializeField] private List<ABaseShopPack>   _listShopPacks;
        [SerializeField] private List<ToggleButton>    _buttons;
        [SerializeField] private RectTransform         _main;
        [SerializeField] private HorizontalLayoutGroup _horizontalLayoutGroup;
        [SerializeField] private float                  _minSwipeDistance = 50f;
        [SerializeField] private List<string>          _listPackIds;

        private Vector2  _touchStartPos;
        private Vector2  _mainStartPos;
        private bool     _isDragging;
        private bool     _isUsingTouch;
        private RectTransform _firstPackRectTransform;
        private float    _packWidth;
        private float    _packSpacing;
        private Canvas   _canvas;

        private void Awake()
        {
            if (_listShopPacks != null && _listShopPacks.Count > 0 && _listShopPacks[0] != null)
            {
                _firstPackRectTransform = _listShopPacks[0].GetComponent<RectTransform>();
                if (_firstPackRectTransform != null)
                {
                    _packWidth = _firstPackRectTransform.sizeDelta.x;
                }
            }

            if (_horizontalLayoutGroup != null)
            {
                _packSpacing = _horizontalLayoutGroup.spacing;
            }

            if (_main != null)
            {
                _canvas = _main.GetComponentInParent<Canvas>();
            }
        }

        public void SetUp()
        {
            float purchaseAmount = 0;
            _listPackIds = PackDataManager.GetSuggestShopPackIds(2, purchaseAmount);
            int max = Mathf.Min(_listShopPacks.Count, _listPackIds.Count);

            for (int i = 0; i < max; i++)
            {
                _listShopPacks[i].Setup(_listPackIds[i]);
            }

            for (int i = max; i < _listShopPacks.Count; i++)
            {
                _listShopPacks[i].gameObject.SetActive(false);
            }

            for (int i = 0; i < _buttons.Count; i++)
            {
                var packIndex = i;
                _buttons[i].onClick += () => OnSelectPack(packIndex);
            }

            OnSelectPack(0);
        }

        private void Update()
        {
            bool hasTouch = Input.touchCount > 0;

            if (hasTouch)
            {
                Touch touch = Input.GetTouch(0);

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        if (!_isDragging)
                        {
                            _isUsingTouch = true;
                            OnDragStart(touch.position);
                        }
                        break;

                    case TouchPhase.Moved:
                        if (_isDragging && _isUsingTouch)
                        {
                            OnDrag(touch.position);
                        }
                        break;

                    case TouchPhase.Ended:
                    case TouchPhase.Canceled:
                        if (_isDragging && _isUsingTouch)
                        {
                            OnDragEnd();
                            _isUsingTouch = false;
                        }
                        break;
                }
            }
            else
            {
                if (_isDragging && _isUsingTouch)
                {
                    OnDragEnd();
                    _isUsingTouch = false;
                }

                if (!_isDragging)
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        _isUsingTouch = false;
                        OnDragStart(Input.mousePosition);
                    }
                }
                else if (!_isUsingTouch)
                {
                    if (Input.GetMouseButton(0))
                    {
                        OnDrag(Input.mousePosition);
                    }
                    else if (Input.GetMouseButtonUp(0))
                    {
                        OnDragEnd();
                    }
                }
            }
        }

        private void OnDragStart(Vector2 screenPos)
        {
            _main?.DOKill();
            _isDragging = true;
            _touchStartPos = screenPos;
            if (_main != null) _mainStartPos = _main.anchoredPosition;
        }

        private void OnDrag(Vector2 screenPos)
        {
            if (_main == null || _canvas == null) return;

            Vector2 deltaScreen = screenPos - _touchStartPos;
            float scaleFactor = _canvas.scaleFactor;
            float deltaX = deltaScreen.x / scaleFactor;

            Vector2 newPos = _mainStartPos;
            newPos.x += deltaX;

            float minX = GetMinX();
            float maxX = GetMaxX();
            newPos.x = Mathf.Clamp(newPos.x, minX, maxX);

            _main.anchoredPosition = newPos;
        }

        private void OnDragEnd()
        {
            _isDragging = false;
            SnapToNearestPack();
        }

        private void SnapToNearestPack()
        {
            if (_main == null) return;

            float currentX = _main.anchoredPosition.x;
            int maxIndex = Mathf.Min(_listShopPacks.Count, _listPackIds.Count) - 1;
            int nearestPackIndex = 0;
            float minDistance = float.MaxValue;

            for (int i = 0; i <= maxIndex; i++)
            {
                float targetX = -i * _packWidth - i * _packSpacing;
                float distance = Mathf.Abs(currentX - targetX);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestPackIndex = i;
                }
            }

            OnSelectPack(nearestPackIndex);
        }

        private float GetMinX()
        {
            int maxIndex = Mathf.Min(_listShopPacks.Count, _listPackIds.Count) - 1;
            return -maxIndex * _packWidth - maxIndex * _packSpacing;
        }

        private float GetMaxX()
        {
            return 0f;
        }

        private void OnSelectPack(int packId)
        {
            foreach (var button in _buttons)
            {
                button.SetState(false);
            }

            _buttons[packId].SetState(true);

            float anchorPosX = -packId * _packWidth - packId * _packSpacing;

            _main?.DOKill();
            _main.DOAnchorPos(new Vector2(anchorPosX, 0), 0.5f).SetEase(Ease.OutBack);
        }
    }
}