// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

using AutoFixture;
using AutoFixture.AutoFakeItEasy;
using Crucible.Common.Testing.Fixtures.SpecimenBuilders;

namespace Crucible.Common.Testing.Fixtures;

public static class CrucibleFixtureFactory
{
    public static IFixture CreateFixture()
    {
        var fixture = new Fixture()
            .Customize(new AutoFakeItEasyCustomization());

        fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        fixture.Customizations.Add(new GuidIdBuilder());
        fixture.Customizations.Add(new DateTimeOffsetBuilder());

        return fixture;
    }
}
