// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Crucible.Common.Testing.Auth;

public class TestAuthenticationHandler(
    IOptionsMonitor<TestAuthenticationHandlerOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder) : AuthenticationHandler<TestAuthenticationHandlerOptions>(options, logger, encoder)
{
    private readonly TestAuthenticationUser _actingUser = options.CurrentValue.Actor;

    public const string AuthenticationSchemeName = "Test";

    public static AuthenticationScheme AuthScheme { get; } = new AuthenticationScheme(
        name: AuthenticationSchemeName,
        displayName: AuthenticationSchemeName,
        handlerType: typeof(TestAuthenticationHandler)
    );

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, _actingUser.Name),
            new(ClaimTypes.NameIdentifier, _actingUser.Id.ToString()),
            new("sub", _actingUser.Id.ToString()),
            new("name", _actingUser.Name),
        };

        if (!string.IsNullOrEmpty(_actingUser.Role))
        {
            claims.Add(new Claim(ClaimTypes.Role, _actingUser.Role));
        }

        foreach (var claim in _actingUser.AdditionalClaims)
        {
            claims.Add(claim);
        }

        var identity = new ClaimsIdentity(claims, AuthScheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, AuthScheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
