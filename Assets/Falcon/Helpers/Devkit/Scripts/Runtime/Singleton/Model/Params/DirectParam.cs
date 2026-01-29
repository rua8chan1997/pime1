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

// ReSharper disable once CheckNamespace
namespace Falcon.Helpers.Devkit
{

    public class NullParamSupply : ISingletonParamSupply
    {
        public ISet<Type> Dependencies { get; }= new HashSet<Type>();

        public object Create()
        {
            return null;
        }
    }

    public class DirectParamSupply : ISingletonParamSupply
    {
        public DirectParamSupply(ISingletonFactory factory)
        {
            Factory = factory;
            Dependencies = new HashSet<Type> { Factory.InstanceType };
        }

        public ISingletonFactory Factory { get; }

        public ISet<Type> Dependencies { get; }
        public object Create()
        {
            return Factory.Instance;
        }
    }
}