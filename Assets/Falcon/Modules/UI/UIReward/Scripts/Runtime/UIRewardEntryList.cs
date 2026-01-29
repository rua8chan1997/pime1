/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-17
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
    public class UIRewardEntryList : MonoBehaviour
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
        public List<RectTransform> points;

        protected (List<(string id, long value)> rewards, string title, string description) _data;
        protected List<UIRewardEntryItem> _listCloneItem = new List<UIRewardEntryItem>();

        protected int _currentPage = 0;
        protected int _totalPages = 0;

        public List<(string id, long value)> DataRewards => _data.rewards;
        public Action onCloseUI;
        public Action onShowCompleteAction;

        public virtual void Init((List<(string id, long value)> rewards, string title, string description) data)
        {
            //Cache
            _data = data;

            btnContinue.onClick.RemoveAllListeners();
            btnContinue.onClick.AddListener(ShowNextPage);
        }

        public virtual void UpdateUI()
        {
            txtTitle.SetText(_data.title);
            txtDescription.SetText(_data.description);

            //Show First Page
            _currentPage = 0;
            _totalPages = Mathf.CeilToInt((float)_data.rewards.Count / points.Count);
            StartCoroutine(IESpawnPage(_currentPage));
        }

        private bool _isRunTweenIn = false;
        
        private int SetPointsActiveRange(int needed)
        {
            int activeCount = Mathf.Clamp(needed, 0, points.Count);
            for (int i = 0; i < points.Count; i++)
                points[i].gameObject.SetActive(i < activeCount);
            return activeCount;
        }

        private IEnumerator IESpawnPage(int pageIndex)
        {
            btnContinue.gameObject.SetActive(false);

            //Destroy All Viewport & Clear Cache
            foreach (var child in viewport.GetComponentsInChildren<UIRewardEntryItem>()) Destroy(child.gameObject);
            _listCloneItem.Clear();

            var uiRewardConfig = Resources.Load<UIRewardConfig>("SO_UI_RewardConfig");
            var wait = new WaitForSeconds(uiRewardConfig.entryListDelayPoolEachItem);

            int itemsPerPage = points.Count;
            int start = pageIndex * itemsPerPage;
            int end = Mathf.Min(start + itemsPerPage, _data.rewards.Count);
            
            onShowCompleteAction?.Invoke();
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
                    cloneItem.transform.position = points[pointIndex].position;
                }

                yield return wait;
            }

            yield return new WaitForSeconds(uiRewardConfig.entryListDelayAcceptFirstContinue);
            btnContinue.gameObject.SetActive(true);
        }

        private void ShowNextPage()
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

                    foreach (var clone in _listCloneItem) clone.transform.DOScale(0, uiRewardConfig.entryListDurationTweenScaleItem / 2).SetEase(Ease.InQuad);

                    yield return new WaitForSeconds(uiRewardConfig.delayNextEntryList);
                    UIReward.Instance.RunCompleted_UIEntryReward(transform);
                    onCloseUI?.Invoke();
                }
            }
        }
    }
}
