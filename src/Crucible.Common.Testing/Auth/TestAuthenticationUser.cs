// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

using System.Security.Claims;

namespace Crucible.Common.Testing.Auth;

public class TestAuthenticationUser
{
    public static readonly Guid DefaultUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public Guid Id { get; set; } = DefaultUserId;
    public string Name { get; set; } = "Integration Tester";
    public string? Role { get; set; }
    public List<Claim> AdditionalClaims { get; set; } = [];
}
