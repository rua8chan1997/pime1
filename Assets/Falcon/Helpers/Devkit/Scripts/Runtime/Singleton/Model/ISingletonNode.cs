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
    public interface ISingletonNode
    {
        ISet<Type> Dependencies { get; }
        Type GenerateType { get; }
        ISingletonFactory BuildFactory(Dictionary<Type, FactoryInfo> factoryInfos);
    }
}