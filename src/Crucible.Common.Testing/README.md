# Crucible.Common.Testing

Copyright 2026 Carnegie Mellon University. All Rights Reserved.

Shared test infrastructure library used by all Crucible .NET API test projects. Provides authentication handlers, test fixtures, data builders, and extension methods for unit and integration testing.

## Overview

This library standardizes testing patterns across 8 Crucible API test projects with utilities for:

- **Authentication/Authorization**: Configurable test auth handlers and always-allow authorization services
- **Data Builders**: Fluent interface for seeding DbContext test data
- **Test Fixtures**: AutoFixture customizations, FakeItEasy builders, and EF Core InMemory context factory
- **Extensions**: HTTP client helpers, JSON serialization, service collection manipulation, and assertion utilities
- **Exception Hierarchy**: Strongly-typed test exceptions for setup and assertion failures

**Target Framework:** .NET 10
**Key Dependencies:** xUnit, FakeItEasy 8.3.0, AutoFixture 4.18.1, Shouldly 4.2.1, Microsoft.AspNetCore.Mvc.Testing, Testcontainers.PostgreSql, Microsoft.EntityFrameworkCore.InMemory 10.0.1

## Directory Structure

```
Crucible.Common.Testing/
├── Auth/
│   ├── TestAuthenticationHandler.cs          # Generic auth handler with configurable claims
│   ├── TestAuthenticationHandlerOptions.cs   # Options with Actor model
│   ├── TestAuthenticationUser.cs             # Test user model (Id, Name, Role, AdditionalClaims)
│   ├── TestAuthorizationService.cs           # Always-allow authorization service
│   └── TestClaimsTransformation.cs           # Pass-through claims transformation
├── Builders/
│   └── DataStateBuilder.cs                   # Generic IDataStateBuilder<TContext> for seeding test data
├── Exceptions/
│   └── CrucibleTestExceptions.cs             # Base exception hierarchy
├── Extensions/
│   ├── AssertionExtensions.cs                # Response content assertions
│   ├── HttpClientExtensions.cs               # DELETE with JSON body
│   ├── SerializationExtensions.cs            # ToJsonBody<T>(), DeserializeResponseAs<T>()
│   └── ServiceCollectionExtensions.cs        # ReplaceService, RemoveService, FindService
└── Fixtures/
    ├── CrucibleAutoDataAttribute.cs          # Base AutoData with common customizations
    ├── FakeBuilder.cs                        # Reflection-based FakeItEasy constructor injection
    ├── TestDbContextFactory.cs               # Creates EF Core InMemory DbContexts (replaces A.Fake<TContext>)
    └── SpecimenBuilders/
        ├── GuidIdBuilder.cs                  # AutoFixture Guid ID builder
        └── DateTimeOffsetBuilder.cs          # UTC DateTimeOffset builder
```

## Key Components

### Auth

Integration test authentication components that bypass real OIDC flows:

- **`TestAuthenticationHandler`**: ASP.NET Core authentication handler that accepts all requests with configurable claims
- **`TestAuthenticationUser`**: Model with `Id` (default: `00000000-0000-0000-0000-000000000001`), `Name` (default: "Integration Tester"), optional `Role`, and `AdditionalClaims` list
- **`TestAuthorizationService`**: `IAuthorizationService` implementation that always returns `AuthorizationResult.Success()`
- **`TestClaimsTransformation`**: Pass-through `IClaimsTransformation` for tests that don't need claim modification

### Builders

**`DataStateBuilder<TContext>`**: Fluent builder for seeding EF Core DbContext instances in integration tests.

Methods:
- `Add<TEntity>(IFixture fixture)` - Generate entity from AutoFixture
- `Add<TEntity>(IFixture fixture, Action<TEntity> entityBuilder)` - Generate and customize entity
- `Add<TEntity>(TEntity entity, Action<TEntity>? entityBuilder = null)` - Add existing entity
- `AddRange<TEntity>(ICollection<TEntity> entities)` - Add multiple entities

### Extensions

**AssertionExtensions**:
- `IsEmpty(HttpContent)` - Check if response body is empty
- `ShouldHaveStatusCode(HttpResponseMessage, HttpStatusCode)` - Assert expected status code

**HttpClientExtensions**:
- `SendDeleteWithJsonContent<TContent>(HttpClient, string, TContent)` - DELETE request with JSON body

**SerializationExtensions**:
- `ToJsonBody<T>(T)` - Serialize object to `StringContent` with camelCase JSON
- `DeserializeResponseAs<T>(HttpResponseMessage)` - Deserialize response body to type
- `DeserializeResponseAs<T>(Task<HttpResponseMessage>)` - Async variant

**ServiceCollectionExtensions**:
- `ReplaceService<I, C>(IServiceCollection)` - Replace interface registration with new implementation
- `ReplaceService<I, C>(IServiceCollection, C)` - Replace with singleton instance
- `RemoveService<I>(IServiceCollection)` - Remove single service registration
- `RemoveServices<I>(IServiceCollection)` - Remove all registrations for interface
- `FindService<T>(IServiceCollection)` - Locate single service descriptor
- `FindServices<I>(IServiceCollection)` - Find all service descriptors for interface

### Fixtures

**`CrucibleAutoDataAttribute`**: xUnit `[Theory]` data attribute with pre-configured AutoFixture:
- `AutoFakeItEasyCustomization` - Auto-generates FakeItEasy mocks for dependencies
- `OmitOnRecursionBehavior` - Prevents infinite loops in object graphs
- `GuidIdBuilder` - Generates unique Guids for properties named "Id"
- `DateTimeOffsetBuilder` - Generates UTC `DateTimeOffset` values

Supports constructor customization: `new CrucibleAutoDataAttribute(fixture => fixture.Customize(...))`

**`FakeBuilder.BuildMeA<T>(params object[])`**: Reflection-based constructor dependency injection. Automatically generates FakeItEasy mocks for constructor parameters not provided as arguments. Constraints:
- Type must have exactly one public constructor
- Constructor parameters must have unique types
- Provided arguments must have unique types

**`TestDbContextFactory`**: Critical helper for creating EF Core InMemory DbContext instances.

**Why this exists**: `EventPublishingDbContext` (used by all Crucible APIs) cannot be proxied by FakeItEasy. Use `TestDbContextFactory.Create<TContext>()` instead of `A.Fake<TContext>()`.

Methods:
- `Create<TContext>()` - Create context with unique in-memory database
- `Create<TContext>(string databaseName)` - Create context with named database (reuse name to share state)

Automatically configures:
- InMemory provider with transaction/navigation warnings suppressed
- Sensitive data logging and detailed errors enabled
- No `EnsureCreated()` call (InMemory databases are created on-demand)

### Exceptions

```csharp
public abstract class CrucibleTestException : Exception
public class CrucibleTestSetupException : CrucibleTestException    // Test configuration errors
public class CrucibleTestAssertionException : CrucibleTestException // Assertion failures
```

## Usage Examples

### Unit Test with TestDbContextFactory

```csharp
using Crucible.Common.Testing.Fixtures;
using Xunit;

public class ProjectServiceTests
{
    [Fact]
    public async Task GetProject_ReturnsProject()
    {
        // Arrange: Create real DbContext with InMemory provider
        var context = TestDbContextFactory.Create<CasterContext>();
        var project = new Project { Id = Guid.NewGuid(), Name = "Test Project" };
        context.Projects.Add(project);
        await context.SaveChangesAsync();

        var service = new ProjectService(context);

        // Act
        var result = await service.GetProjectAsync(project.Id);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe("Test Project");
    }
}
```

### Unit Test with CrucibleAutoDataAttribute

```csharp
using Crucible.Common.Testing.Fixtures;
using Xunit;

public class WorkspaceServiceTests
{
    [Theory, CrucibleAutoData]
    public async Task CreateWorkspace_AddsToContext(
        Workspace workspace,
        [Frozen] IMapper mapper,
        WorkspaceService sut)
    {
        // AutoFixture generates workspace, auto-mocks dependencies, injects into sut
        var result = await sut.CreateWorkspaceAsync(workspace);

        result.ShouldNotBeNull();
        A.CallTo(() => mapper.Map<WorkspaceEntity>(workspace)).MustHaveHappened();
    }
}
```

### Integration Test with TestAuthenticationHandler

```csharp
using Crucible.Common.Testing.Auth;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

public class ProjectsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProjectsControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace real auth with test handler
                services.AddAuthentication(TestAuthenticationHandler.AuthenticationSchemeName)
                    .AddScheme<TestAuthenticationHandlerOptions, TestAuthenticationHandler>(
                        TestAuthenticationHandler.AuthenticationSchemeName, options =>
                        {
                            options.Actor = new TestAuthenticationUser
                            {
                                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                                Name = "Admin User",
                                Role = "Administrator"
                            };
                        });

                // Replace authorization to always allow
                services.ReplaceService<IAuthorizationService, TestAuthorizationService>();
            });
        });
    }

    [Fact]
    public async Task GetProjects_ReturnsOk()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/projects");

        response.ShouldHaveStatusCode(HttpStatusCode.OK);
        var projects = await response.DeserializeResponseAs<List<Project>>();
        projects.ShouldNotBeNull();
    }
}
```

### Integration Test with DataStateBuilder

```csharp
using Crucible.Common.Testing.Builders;
using Crucible.Common.Testing.Extensions;
using Crucible.Common.Testing.Fixtures;

[Theory, CrucibleAutoData]
public async Task GetView_ReturnsViewWithTeams(IFixture fixture)
{
    // Arrange: Seed database with fluent builder
    var context = TestDbContextFactory.Create<PlayerContext>();
    var viewId = Guid.NewGuid();

    new DataStateBuilder<PlayerContext>(context)
        .Add<ViewEntity>(fixture, v => v.Id = viewId)
        .Add<TeamEntity>(fixture, t => t.ViewId = viewId)
        .Add<TeamEntity>(fixture, t => t.ViewId = viewId);

    await context.SaveChangesAsync();

    // Act & Assert
    var service = new ViewService(context);
    var result = await service.GetViewAsync(viewId);
    result.Teams.Count.ShouldBe(2);
}
```

### HTTP Client Extensions

```csharp
using Crucible.Common.Testing.Extensions;

// DELETE with JSON body
var deleteRequest = new DeleteResourceRequest { ResourceIds = [id1, id2] };
var response = await httpClient.SendDeleteWithJsonContent("/api/resources", deleteRequest);

// Serialize request body
var createRequest = new CreateProjectRequest { Name = "Test" };
var content = createRequest.ToJsonBody();
var response = await httpClient.PostAsync("/api/projects", content);

// Deserialize response
var project = await response.DeserializeResponseAs<Project>();
```

### Service Collection Extensions

```csharp
using Crucible.Common.Testing.Extensions;

// Replace service implementation
services.ReplaceService<IProjectService, MockProjectService>();

// Replace with singleton instance
var mockService = new MockProjectService();
services.ReplaceService<IProjectService>(mockService);

// Find and verify service registration
var descriptor = services.FindService<IProjectService>();
descriptor.ShouldNotBeNull();
descriptor.Lifetime.ShouldBe(ServiceLifetime.Scoped);
```

## Referencing from Test Projects

Add package reference in your `*.Tests.csproj`:

```xml
<ItemGroup>
  <ProjectReference Include="..\..\libraries\crucible-common-dotnet\src\Crucible.Common.Testing\Crucible.Common.Testing.csproj" />
</ItemGroup>
```

Import namespace in test files:

```csharp
using Crucible.Common.Testing.Auth;
using Crucible.Common.Testing.Builders;
using Crucible.Common.Testing.Extensions;
using Crucible.Common.Testing.Fixtures;
```

## NuGet Dependencies

Core testing frameworks:
- **xUnit** 2.9.3 - Test framework
- **FakeItEasy** 8.3.0 - Mocking library
- **AutoFixture** 4.18.1 - Test data generation
- **AutoFixture.AutoFakeItEasy** 4.18.1 - FakeItEasy integration
- **AutoFixture.Xunit2** 4.18.1 - xUnit integration
- **Shouldly** 4.2.1 - Assertion library
- **Microsoft.AspNetCore.Mvc.Testing** 10.0.1 - Integration test infrastructure
- **Microsoft.EntityFrameworkCore.InMemory** 10.0.1 - In-memory database provider
- **Testcontainers.PostgreSql** 4.0.0 - PostgreSQL Docker containers for integration tests
- **MockQueryable.FakeItEasy** 7.0.3 - Queryable mock support
- **coverlet.collector** 6.0.2 - Code coverage collection

## Best Practices

1. **Use `TestDbContextFactory` instead of `A.Fake<DbContext>()`** - EventPublishingDbContext cannot be proxied
2. **Leverage `CrucibleAutoDataAttribute`** - Reduces boilerplate for dependency injection in unit tests
3. **Use `DataStateBuilder` for complex test data** - Fluent interface improves readability over manual DbSet.Add() calls
4. **Replace `IAuthorizationService` in integration tests** - Bypass complex permission checks with `TestAuthorizationService`
5. **Reuse database names in `TestDbContextFactory.Create(name)`** - Share state across multiple context instances in same test
6. **Use `ShouldHaveStatusCode()` for clearer error messages** - Throws `CrucibleTestAssertionException` with expected vs actual status codes

## License

Copyright 2026 Carnegie Mellon University. All Rights Reserved.
Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.
