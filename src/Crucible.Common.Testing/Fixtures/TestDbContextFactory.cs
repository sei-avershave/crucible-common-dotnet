// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Crucible.Common.Testing.Fixtures;

/// <summary>
/// Creates real DbContext instances backed by the EF Core InMemory provider.
/// Use this instead of A.Fake&lt;TContext&gt;() since EventPublishingDbContext
/// cannot be proxied by FakeItEasy.
/// </summary>
public static class TestDbContextFactory
{
    /// <summary>
    /// Creates a new TContext instance using InMemory provider with a unique database name.
    /// </summary>
    public static TContext Create<TContext>() where TContext : DbContext
    {
        return Create<TContext>(Guid.NewGuid().ToString());
    }

    /// <summary>
    /// Creates a new TContext instance using InMemory provider with the specified database name.
    /// Reuse the same name to share state across multiple context instances.
    /// </summary>
    public static TContext Create<TContext>(string databaseName) where TContext : DbContext
    {
        var options = new DbContextOptionsBuilder<TContext>()
            .UseInMemoryDatabase(databaseName)
            .ConfigureWarnings(w =>
            {
                w.Ignore(InMemoryEventId.TransactionIgnoredWarning);
                // Ignore model validation warnings for properties like Dictionary that InMemory can't handle
                w.Ignore(CoreEventId.NavigationBaseIncludeIgnored);
                w.Ignore(RelationalEventId.ModelValidationKeyDefaultValueWarning);
            })
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors()
            .Options;

        var context = (TContext)Activator.CreateInstance(typeof(TContext), options)!;
        // Don't call EnsureCreated() for InMemory - it validates the model and can fail with
        // provider-specific types (like PostgreSQL hstore for Dictionary<string, string>)
        // InMemory databases are created on-demand when first accessed
        return context;
    }
}
