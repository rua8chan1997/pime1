using System.Collections.Generic;
using UnityEngine;

namespace Falcon.Modules.Events.DailyMission.Runtime
{
    [System.Serializable]
    public class UIPool<T> where T : MonoBehaviour
    {
        private readonly Transform container;
        private readonly T prefab;
        private readonly List<T> activeList = new List<T>();
        private readonly Queue<T> poolQueue = new Queue<T>();

        public IReadOnlyList<T> ActiveList => activeList;

        public UIPool(T prefab, Transform container)
        {
            this.prefab = prefab;
            this.container = container;
        }

        public T Spawn()
        {
            T element = poolQueue.Count > 0 ? poolQueue.Dequeue() : Object.Instantiate(prefab, container);
            element.gameObject.SetActive(true);
            activeList.Add(element);
            return element;
        }

        public void Despawn(T element)
        {
            if (element == null) return;
            if (activeList.Remove(element))
            {
                element.gameObject.SetActive(false);
                poolQueue.Enqueue(element);
            }
        }

        public void DespawnAll()
        {
            foreach (var e in activeList)
            {
                e.gameObject.SetActive(false);
                poolQueue.Enqueue(e);
            }
            activeList.Clear();
        }
    }
}