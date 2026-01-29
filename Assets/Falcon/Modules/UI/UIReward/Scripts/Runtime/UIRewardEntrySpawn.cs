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
using UnityEngine;

namespace Falcon.Modules.UI.Reward.Runtime
{
    public class UIRewardEntrySpawn : MonoBehaviour
    {
        public UIRewardEntryItem item;
        public RectTransform viewport;

        protected (List<(string id, long value)> rewards, Transform target) _data;

        public List<(string id, long value)> DataRewards => _data.rewards;
        public Action onCloseUI;

        public virtual void Init((List<(string id, long value)> rewards, Transform target) data)
        {
            //Cache
            _data = data;
        }

        public virtual void UpdateUI()
        {
            var target = _data.target.transform;
            var rewards = _data.rewards;
            var uiRewardConfig = Resources.Load<UIRewardConfig>("SO_UI_RewardConfig");

            StartCoroutine(IESpawn());
            IEnumerator IESpawn()
            {
                var wait = new WaitForSeconds(uiRewardConfig.entrySpawnDelayPoolEachItem);

                for (int i = 0; i < rewards.Count; i++)
                {
                    var cloneItem = Instantiate(item, viewport);
                    cloneItem.SetItemData(rewards[i]);
                    cloneItem.transform.position = new Vector3
                    (
                        target.position.x + UnityEngine.Random.Range(uiRewardConfig.entrySpawnPositionRangeX.x, uiRewardConfig.entrySpawnPositionRangeX.y),
                        target.position.y + UnityEngine.Random.Range(uiRewardConfig.entrySpawnPositionRangeY.x, uiRewardConfig.entrySpawnPositionRangeY.y),
                        target.position.z
                    );
                    cloneItem.transform.DOMoveY(uiRewardConfig.entrySpawnValueRelativeMoveYItem, uiRewardConfig.entrySpawnDurationTweenMoveYItem)
                    .SetDelay(uiRewardConfig.entrySpawnDelayTweenMoveYItem)
                    .SetRelative(true)
                    .SetEase(Ease.InOutSine).OnComplete(() => cloneItem.gameObject.SetActive(false));
                    cloneItem.gameObject.SetActive(true);
                    cloneItem.name = $"{item.name}_{i}";
                    yield return wait;
                }

                yield return new WaitForSeconds(uiRewardConfig.delayNextEntrySpawn);
                UIReward.Instance.RunCompleted_UIEntryReward(transform);
                onCloseUI?.Invoke();
            }
        }
    }
}
