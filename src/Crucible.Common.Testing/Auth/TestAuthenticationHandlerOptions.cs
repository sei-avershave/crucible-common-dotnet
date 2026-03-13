// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

using Microsoft.AspNetCore.Authentication;

namespace Crucible.Common.Testing.Auth;

public class TestAuthenticationHandlerOptions : AuthenticationSchemeOptions
{
    public TestAuthenticationUser Actor { get; set; } = new();
}
