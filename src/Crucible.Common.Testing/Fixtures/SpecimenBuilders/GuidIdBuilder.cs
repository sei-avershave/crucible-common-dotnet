// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

using System.Reflection;
using AutoFixture.Kernel;

namespace Crucible.Common.Testing.Fixtures.SpecimenBuilders;

public class GuidIdBuilder : ISpecimenBuilder
{
    public object Create(object request, ISpecimenContext context)
    {
        var name = string.Empty;
        Type argumentType = typeof(object);

        if (request is PropertyInfo pi)
        {
            name = pi.Name;
            argumentType = pi.PropertyType;
        }

        if (request is ParameterInfo rpi)
        {
            name = rpi.Name ?? string.Empty;
            argumentType = rpi.ParameterType;
        }

        if (!string.IsNullOrEmpty(name) && name == "Id" && argumentType == typeof(Guid))
        {
            return Guid.NewGuid();
        }

        return new NoSpecimen();
    }
}
