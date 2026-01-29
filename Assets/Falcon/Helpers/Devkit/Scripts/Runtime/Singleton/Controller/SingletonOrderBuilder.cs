/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-12-17
 */
using System;
using System.Collections.Generic;
using System.Linq;

// ReSharper disable once CheckNamespace
namespace Falcon.Helpers.Devkit
{
    public class SingletonOrderBuilder
    {
        private readonly Dictionary<Type, NodeInfo> _nodes;

        public SingletonOrderBuilder()
        {
        }

        /// <summary>
        ///     Sắp xếp thứ tự khởi tạo các Type dựa trên phụ thuộc và kiểm tra deadlock.
        /// </summary>
        private void SortTasksAndCheckDeadlock()
        {
            Queue<NodeInfo> queue = new Queue<NodeInfo>(_nodes.OrderBy(entry => entry.Value.Dependents.Count)
                .Select(entry => entry.Value));
            var resolvedTypes = new HashSet<Type>();
            while (queue.Count > 0)
            {
                var doneSmt = false;
                for (var queueIndex = 0; queueIndex < queue.Count; queueIndex++)
                {
                    var info = queue.Dequeue();
                    if (!resolvedTypes.IsSupersetOf(info.Dependents))
                    {
                        queue.Enqueue(info);
                        continue;
                    }

                    info.DependencyOrder = _nodes.Count - queue.Count;
                    resolvedTypes.Add(info.Node.GenerateType);
                    doneSmt = true;
                }

                if (!doneSmt) CheckDeadLock(new HashSet<NodeInfo>(queue));
            }
        }

        private void CheckDeadLock(ISet<NodeInfo> remaining)
        {
            foreach (var info in remaining) CheckDeadLockRecursion(info.Node.GenerateType, new List<Type>());
        }

        private void CheckDeadLockRecursion(Type current, List<Type> tracks)
        {
            tracks.Add(current);
            var dependentTypes = _nodes[current].Dependents;
        }

        public Dictionary<Type, FactoryInfo> Factories()
        {
            SortTasksAndCheckDeadlock();
            Dictionary<Type, FactoryInfo> factories = new Dictionary<Type, FactoryInfo>();
            foreach (var nodeInfo in _nodes.Values.OrderBy(info => info.DependencyOrder).ToList())
            {
                var factory = nodeInfo.Node.BuildFactory(factories);
                factories[nodeInfo.Node.GenerateType] = new FactoryInfo(factory, nodeInfo.DependencyOrder);
            }

            return factories;
        }
    }
}