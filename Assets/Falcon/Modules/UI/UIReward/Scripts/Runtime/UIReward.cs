/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-17
*/

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Falcon.Helpers.EventBus;
using UnityEngine;

namespace Falcon.Modules.UI.Reward.Runtime
{
    public class UIReward : MonoBehaviour
    {
        public static UIReward Instance;

        public const string EVENT_ENTRY_LIST = "falcon.modules.ui.reward_entry_list";
        public const string EVENT_ENTRY_CHEST = "falcon.modules.ui.reward_entry_chest";
        public const string EVENT_ENTRY_SPAWN = "falcon.modules.ui.reward_entry_spawn";

        public UIRewardEntryList uiEntryList;
        public UIRewardEntryChest uiEntryChest;
        public UIRewardEntrySpawn uiEntrySpawn;
        public RectTransform viewport;

        protected List<Transform> _listCloneUIEntry = new List<Transform>();
        protected Transform _currentUIEntry = null;

        public Transform CurrentUIEntry => _currentUIEntry;

        protected virtual void Awake()
        {
            Instance = this;
            uiEntryList.gameObject.SetActive(false);
            uiEntryChest.gameObject.SetActive(false);
            uiEntrySpawn.gameObject.SetActive(false);
        }

        protected virtual void OnDestroy()
        {
            Instance = null;
        }

        protected virtual void OnEnable()
        {
            GameEvent<(List<(string id, long value)> rewards, string title, string description)>.Register(EVENT_ENTRY_LIST, CreateEntryList, this);
            GameEvent<(List<(string id, long value)> rewards, string title, string description, Transform target, Transform chest)>.Register(EVENT_ENTRY_CHEST, CreateEntryChest, this);
            GameEvent<(List<(string id, long value)> rewards, Transform target)>.Register(EVENT_ENTRY_SPAWN, CreateEntrySpawn, this);
        }

        protected virtual void OnDisable()
        {
            GameEvent<(List<(string id, long value)> rewards, string title, string description)>.Unregister(EVENT_ENTRY_LIST, CreateEntryList, this);
            GameEvent<(List<(string id, long value)> rewards, string title, string description, Transform target, Transform chest)>.Unregister(EVENT_ENTRY_CHEST, CreateEntryChest, this);
            GameEvent<(List<(string id, long value)> rewards, Transform target)>.Unregister(EVENT_ENTRY_SPAWN, CreateEntrySpawn, this);
        }

        private void OpenUI_Reward()
        {
            if (_listCloneUIEntry.Count == 0) return;
            if (_listCloneUIEntry.Find(x => x.gameObject.activeInHierarchy)) return;

            var firstItem = _listCloneUIEntry.FirstOrDefault(x => !x.gameObject.activeInHierarchy);
            firstItem.gameObject.SetActive(true);
            firstItem.name = $"{firstItem.name}_(1)";

            if (firstItem.TryGetComponent<UIRewardEntryList>(out var compList)) compList.UpdateUI();
            if (firstItem.TryGetComponent<UIRewardEntryChest>(out var comChest)) comChest.UpdateUI();
            if (firstItem.TryGetComponent<UIRewardEntrySpawn>(out var compSpawn)) compSpawn.UpdateUI();

            //Cache 
            _currentUIEntry = firstItem;
        }

        public void CreateEntryList((List<(string id, long value)> rewards, string title, string description) data)
        {
            if (data.rewards == null || data.rewards.Count == 0) return;

            var cloneUIEntry = Instantiate(uiEntryList, viewport);
            cloneUIEntry.Init(data);
            cloneUIEntry.name = $"{uiEntryList.name}_(0)";

            //Cache
            _listCloneUIEntry.Add(cloneUIEntry.transform);

            OpenUI_Reward();
        }

        public void CreateEntryChest((List<(string id, long value)> rewards, string title, string description, Transform target, Transform chest) data)
        {
            if (data.rewards == null || data.rewards.Count == 0) return;

            var cloneUIEntry = Instantiate(uiEntryChest, viewport);
            cloneUIEntry.Init(data);
            cloneUIEntry.name = $"{uiEntryChest.name}_(0)";

            //Cache
            _listCloneUIEntry.Add(cloneUIEntry.transform);

            OpenUI_Reward();
        }

        public void CreateEntrySpawn((List<(string id, long value)> rewards, Transform target) data)
        {
            if (data.target == null || data.rewards == null || data.rewards.Count == 0) return;

            var cloneUIEntry = Instantiate(uiEntrySpawn, viewport);
            cloneUIEntry.Init(data);
            cloneUIEntry.name = $"{uiEntrySpawn.name}_(0)";

            //Cache
            _listCloneUIEntry.Add(cloneUIEntry.transform);

            OpenUI_Reward();
        }

        public virtual void RunCompleted_UIEntryReward(Transform cloneUIEntry)
        {
            if (_listCloneUIEntry.Contains(cloneUIEntry))
            {
                _listCloneUIEntry.Remove(cloneUIEntry);

                //Disable raycast - Using CanvasGroup
                if (!cloneUIEntry.TryGetComponent<CanvasGroup>(out var canvasGroup))
                {
                    canvasGroup = cloneUIEntry.gameObject.AddComponent<CanvasGroup>();
                }
                canvasGroup.blocksRaycasts = false;

                //Destroy entry - After 3s
                cloneUIEntry.name = $"{cloneUIEntry.name}_(2)";
                Destroy(cloneUIEntry.gameObject, 3f);
            }

            StartCoroutine(IENextEntry());
            IEnumerator IENextEntry()
            {
                yield return new WaitForEndOfFrame();
                OpenUI_Reward();
            }
        }

        public static string FormatDurationFromMilliseconds(long milliseconds)
        {
            System.TimeSpan duration = System.TimeSpan.FromMilliseconds(milliseconds);

            if (duration.TotalHours >= 24)
            {
                int days = duration.Days;
                int hours = duration.Hours;

                string result = $"{days}d";
                if (hours > 0)
                    result += $" {hours}h";

                return result;
            }
            else
            {
                int hours = duration.Hours;
                int minutes = duration.Minutes;

                string result = "";

                if (hours > 0)
                    result += $"{hours}h";
                if (minutes > 0)
                    result += (result != "" ? " " : "") + $"{minutes}m";

                return string.IsNullOrEmpty(result) ? "0m" : result;
            }
        }
        
        public static string FormatDurationFromMinutes(int minutes)
        {
            System.TimeSpan duration = System.TimeSpan.FromMinutes(minutes);

            if (duration.TotalHours >= 24)
            {
                int days = duration.Days;
                int hours = duration.Hours;

                string result = $"{days}d";
                if (hours > 0)
                    result += $" {hours}h";

                return result;
            }
            else
            {
                int hours = duration.Hours;
                int mins = duration.Minutes;

                string result = "";

                if (hours > 0)
                    result += $"{hours}h";
                if (mins > 0)
                    result += (result != "" ? " " : "") + $"{mins}m";

                return string.IsNullOrEmpty(result) ? "0m" : result;
            }
        }
    } 
}
