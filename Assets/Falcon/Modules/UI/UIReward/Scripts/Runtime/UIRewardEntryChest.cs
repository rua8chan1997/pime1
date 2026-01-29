/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-08-13
*/

using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Reward.Runtime
{
    public class UIRewardEntryChest : MonoBehaviour
    {
        public UIRewardEntryItem item;
        public RectTransform viewport;

        public TextMeshProUGUI txtTitle;
        public TextMeshProUGUI txtDescription;
        public Button btnContinue;

        [Header("Tween")]
        public Image imgBackground;
        public RectTransform rectTMPAction;
        public RectTransform rectTMPTitle;
        public RectTransform rectTMPDescription;

        [Header("Points")]
        public RectTransform targetChest;
        public UIRewardEntryChestPointPattern pointPattern;

        protected (List<(string id, long value)> rewards, string title, string description, Transform target, Transform chest) _data;
        protected List<UIRewardEntryItem> _listCloneItem = new List<UIRewardEntryItem>();

        protected int _currentPage = 0;
        protected int _totalPages = 0;
        protected Transform _chest;
        protected EntryChestAnimation _chestAnimation;

        public List<(string id, long value)> DataRewards => _data.rewards;
        public Action onCloseUI;

        public virtual void Init((List<(string id, long value)> rewards, string title, string description, Transform target, Transform chest) data)
        {
            //Cache
            _data = data;

            btnContinue.onClick.RemoveAllListeners();
            btnContinue.onClick.AddListener(ShowOpenChest);
        }

        public virtual void UpdateUI()
        {
            txtTitle.SetText(_data.title);
            txtDescription.SetText(_data.description);

            _currentPage = 0;
            _totalPages = Mathf.CeilToInt((float)_data.rewards.Count / pointPattern.Points.Count);

            StartCoroutine(IEOpenChest());
        }
        
        protected virtual IEnumerator IEOpenChest()
        {
            btnContinue.gameObject.SetActive(false);

            var uiRewardConfig = Resources.Load<UIRewardConfig>("SO_UI_RewardConfig");
            _chest = Instantiate(_data.chest, transform);
            _chestAnimation = _chest.GetComponent<EntryChestAnimation>();

            if (_chestAnimation != null) _chestAnimation.Spawn();

            _chest.transform.position = _data.target.transform.position;
            _chest.transform.DOScale(uiRewardConfig.entryChestTweenScale, uiRewardConfig.entryChestDurationTweenScale).SetEase(Ease.InQuad);
            yield return JumpWorld(_chest.transform, targetChest.transform, uiRewardConfig.entryChestHeightJump, uiRewardConfig.entryChestDurationJump);

            yield return new WaitForEndOfFrame();
            if (_chestAnimation != null) _chestAnimation.Ready();
            btnContinue.gameObject.SetActive(true);
        }
        
        protected virtual IEnumerator JumpWorld(Transform chest, Transform target, float jumpHeight, float duration)
        {
            Vector3 QuadBezier(Vector3 a, Vector3 b, Vector3 c, float t)
            {
                var ab = Vector3.Lerp(a, b, t);
                var bc = Vector3.Lerp(b, c, t);
                return Vector3.Lerp(ab, bc, t);
            }
            
            Vector3 start = chest.position;
            Vector3 end   = target.position;

            // Đỉnh nằm giữa theo XZ, và cao hơn điểm cao nhất + jumpHeight
            Vector3 mid = (start + end) * 0.5f;
            float apexY = Mathf.Max(start.y, end.y) + Mathf.Abs(jumpHeight);
            Vector3 control = new Vector3(mid.x, apexY, mid.z);

            // Animate t=0→1, cập nhật vị trí theo Bezier (world-space)
            yield return DOTween.To(() => 0f, t => {
                chest.position = QuadBezier(start, control, end, t);
            }, 1f, duration)
            .SetEase(Ease.Linear) // giữ hình parabol chuẩn, không bị ease làm méo
            .WaitForCompletion();
        }

        protected virtual IEnumerator IESpawnPage(int pageIndex)
        {
            btnContinue.gameObject.SetActive(false);

            //Destroy All Viewport & Clear Cache
            foreach (var child in viewport.GetComponentsInChildren<UIRewardEntryItem>()) Destroy(child.gameObject);
            _listCloneItem.Clear();

            var uiRewardConfig = Resources.Load<UIRewardConfig>("SO_UI_RewardConfig");
            var wait = new WaitForSeconds(uiRewardConfig.entryListDelayPoolEachItem);

            var points = pointPattern.Points;
            int itemsPerPage = points.Count;
            int start = pageIndex * itemsPerPage;
            int end = Mathf.Min(start + itemsPerPage, _data.rewards.Count);

            //State Points Active / Deactive
            int itemsThisPage = end - start;
            SetPointsActiveRange(itemsThisPage);
            yield return new WaitForEndOfFrame();

            for (int i = start; i < end; i++)
            {
                var cloneItem = Instantiate(item, viewport);
                cloneItem.SetItemData(_data.rewards[i]);
                cloneItem.gameObject.SetActive(true);
                cloneItem.name = $"{item.name}_{i}";
                _listCloneItem.Add(cloneItem);

                int pointIndex = (i - start) % points.Count;
                if (pointIndex < points.Count)
                {
                    var cloneRectTransform = cloneItem.GetComponent<RectTransform>();
                    cloneRectTransform.position = targetChest.position;
                    cloneRectTransform.DOMove(points[pointIndex].position, uiRewardConfig.entryChestDurationMoveItem).SetEase(Ease.OutBack);
                }

                yield return wait;
            }

            yield return new WaitForSeconds(uiRewardConfig.entryListDelayAcceptFirstContinue);
            btnContinue.gameObject.SetActive(true);
        }

        protected virtual int SetPointsActiveRange(int needed)
        {
            var points = pointPattern.Points;
            var activeCount = Mathf.Clamp(needed, 0, points.Count);
            pointPattern.LoadPositionPoints(activeCount);
            return activeCount;
        }

        protected virtual void ShowOpenChest()
        {
            //BtnContinue From Open Chest -> Next Page
            btnContinue.gameObject.SetActive(false);
            btnContinue.onClick.RemoveAllListeners();
            btnContinue.onClick.AddListener(ShowNextPage);

            StartCoroutine(IEShowFirstPage());
            IEnumerator IEShowFirstPage()
            {
                if (_chestAnimation != null)
                {
                    _chestAnimation.Open();
                    yield return new WaitForSeconds(_chestAnimation.durationOpenComplete);
                }
                else
                {
                    yield return new WaitForEndOfFrame();
                }

                _currentPage = 0;
                _totalPages = Mathf.CeilToInt((float)_data.rewards.Count / pointPattern.Points.Count);
                StartCoroutine(IESpawnPage(_currentPage));
            }   
        }

        protected virtual void ShowNextPage()
        {
            if (_currentPage + 1 < _totalPages)
            {
                _currentPage++;
                StartCoroutine(IESpawnPage(_currentPage));
            }
            else
            {
                StartCoroutine(IECloseUI());
                IEnumerator IECloseUI()
                {
                    btnContinue.gameObject.SetActive(false);

                    //Tween Out
                    var uiRewardConfig = Resources.Load<UIRewardConfig>("SO_UI_RewardConfig");
                    imgBackground.DOFade(0, uiRewardConfig.entryListDurationTweenFadeBackground).SetEase(Ease.InOutSine);
                    rectTMPTitle.transform.DOScale(0, uiRewardConfig.entryListDurationTweenScaleTitle).SetEase(Ease.InBack);
                    rectTMPDescription.transform.DOScale(0, uiRewardConfig.entryListDurationTweenScaleDescription).SetEase(Ease.InBack);
                    rectTMPAction.transform.DOScale(0, uiRewardConfig.entryListDurationTweenScaleContinue).SetEase(Ease.InOutSine);

                    foreach (var clone in _listCloneItem) clone.transform.DOScale(0, uiRewardConfig.entryListDurationTweenScaleItem).SetEase(Ease.InBack);
                    _chest.DOScale(0, uiRewardConfig.entryChestDurationTweenScale / 2).SetEase(Ease.InQuad);

                    yield return new WaitForSeconds(uiRewardConfig.delayNextEntryChest);
                    UIReward.Instance.RunCompleted_UIEntryReward(transform);
                    onCloseUI?.Invoke();
                }
            }
        }
    }
}
