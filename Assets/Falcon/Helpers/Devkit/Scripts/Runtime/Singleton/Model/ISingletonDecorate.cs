/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-12-17
 */
using System;
using System.Collections.Generic;
using System.Reflection;
 

// ReSharper disable once CheckNamespace
namespace Falcon.Helpers.Devkit
{
    public interface ISingletonDecorateRequirement
    {
        ISet<Type> Dependencies { get; }
        ISingletonDecorateSupply ToSupply(Dictionary<Type, FactoryInfo> factoryInfos);
    }

    public interface ISingletonDecorateSupply
    {
        ISet<Type> Dependencies { get; }
        void Decorate(IMySingleton singleton);
    }

    public class FieldDecorateRequirement : ISingletonDecorateRequirement
    {
        public ISingletonParamRequirement ParamRequirement { get; }
        public FieldInfo FieldInfo { get; }
        public ISet<Type> Dependencies { get; } = new HashSet<Type>();

        public ISingletonDecorateSupply ToSupply(Dictionary<Type, FactoryInfo> factoryInfos)
        {
            return new FieldDecorateSupply(FieldInfo, ParamRequirement.ToResponse(factoryInfos));
        }
    }

    public class FieldDecorateSupply : ISingletonDecorateSupply
    {
        public FieldDecorateSupply(FieldInfo fieldInfo, ISingletonParamSupply paramSupply)
        {
            FieldInfo = fieldInfo;
            ParamSupply = paramSupply;
        }

        public FieldInfo FieldInfo { get; }
        public ISingletonParamSupply ParamSupply { get; }

        public ISet<Type> Dependencies => ParamSupply.Dependencies;

        public void Decorate(IMySingleton singleton)
        {
            FieldInfo.SetValue(singleton, ParamSupply.Create());
        }
    }

    public class PropertyDecorateRequirement : ISingletonDecorateRequirement
    {
        public ISingletonParamRequirement ParamRequirement { get; }
        public PropertyInfo PropertyInfo { get; }
        public ISet<Type> Dependencies { get; } = new HashSet<Type>();

        public ISingletonDecorateSupply ToSupply(Dictionary<Type, FactoryInfo> factoryInfos)
        {
            return new PropertyDecorateSupply(PropertyInfo, ParamRequirement.ToResponse(factoryInfos), Dependencies);
        }
    }

    public class PropertyDecorateSupply : ISingletonDecorateSupply
    {
        public PropertyDecorateSupply(PropertyInfo propertyInfo, ISingletonParamSupply paramSupply, ISet<Type> dependencies)
        {
            PropertyInfo = propertyInfo;
            ParamSupply = paramSupply;
            Dependencies = dependencies;
        }

        public PropertyInfo PropertyInfo { get; }
        public ISingletonParamSupply ParamSupply { get; }

        public ISet<Type> Dependencies { get; }

        public void Decorate(IMySingleton singleton)
        {
            PropertyInfo.SetValue(singleton, ParamSupply.Create());
        }
    }
}