/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-12-17
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using JetBrains.Annotations;

// ReSharper disable once CheckNamespace
namespace Falcon.Helpers.Devkit
{
    public interface ISingletonCreateRequirement
    {
        ISet<Type> Dependencies { get; }
         Type InstanceType { get; }
        ISingletonCreateSupply ToSupply(Dictionary<Type, FactoryInfo> factoryInfos);
    }

    public interface ISingletonCreateSupply
    {
        ISet<Type> Dependencies { get; }
         Type InstanceType { get; }
        IMySingleton Create();
    }


    public class ConstructorCreateSupply : ISingletonCreateSupply
    {
        public Type InstanceType { get; }
        [CanBeNull] public ConstructorInfo ConstructorInfo { get; }
        public List<ISingletonParamSupply> ParamSupplies { get; }

        public ISet<Type> Dependencies { get; }

        public IMySingleton Create()
        {
            return ConstructorInfo == null
                ? Activator.CreateInstance(InstanceType).As<IMySingleton>()
                : ConstructorInfo.Invoke(ParamSupplies.Select(param => param.Create()).ToArray()).As<IMySingleton>();
        }
    }
}