// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

using FakeItEasy.Sdk;

namespace Crucible.Common.Testing.Fixtures;

public static class FakeBuilder
{
    public static T BuildMeA<T>(params object[] fixedParameterValues) where T : class
    {
        if (fixedParameterValues.GroupBy(v => v.GetType()).Count() < fixedParameterValues.Length)
        {
            throw new CrucibleTestSetupException(
                $"Can't FakeBuild a {typeof(T).Name} because two or more of the supplied parameter values are of the same type.");
        }

        var constructors = typeof(T).GetConstructors();

        if (constructors.Length > 1)
            throw new CrucibleTestSetupException(
                $"Can't FakeBuild a {typeof(T).Name} because it has multiple constructors.");

        if (constructors.Length == 0)
            throw new CrucibleTestSetupException(
                $"Can't FakeBuild a {typeof(T).Name} because it has no public constructors.");

        var constructor = constructors[0];
        var parameters = constructor.GetParameters();

        if (parameters.GroupBy(v => v.ParameterType).Count() < parameters.Length)
            throw new CrucibleTestSetupException(
                $"Can't FakeBuild a {typeof(T).Name} because its constructor has multiple parameters of the same type.");

        var parametersToConstructor = new List<object>();
        foreach (var parameter in parameters)
        {
            var fixedParameterValue = fixedParameterValues
                .FirstOrDefault(v => parameter.ParameterType.IsAssignableFrom(v.GetType()));

            if (fixedParameterValue != null)
                parametersToConstructor.Add(fixedParameterValue);
            else
                parametersToConstructor.Add(Create.Fake(parameter.ParameterType));
        }

        var retVal = constructor.Invoke(parametersToConstructor.ToArray()) as T
            ?? throw new CrucibleTestSetupException(
                $"Can't FakeBuild a {typeof(T).Name} - Constructor returned null");

        return retVal;
    }
}
