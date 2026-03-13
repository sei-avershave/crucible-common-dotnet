// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

using AutoFixture;
using Microsoft.EntityFrameworkCore;

namespace Crucible.Common.Testing.Builders;

public interface IDataStateBuilder<TContext> where TContext : DbContext
{
    IDataStateBuilder<TContext> Add<TEntity>(IFixture fixture) where TEntity : class;
    IDataStateBuilder<TContext> Add<TEntity>(IFixture fixture, Action<TEntity> entityBuilder) where TEntity : class;
    IDataStateBuilder<TContext> Add<TEntity>(TEntity entity, Action<TEntity>? entityBuilder = null) where TEntity : class;
    IDataStateBuilder<TContext> AddRange<TEntity>(ICollection<TEntity> entities) where TEntity : class;
}

public class DataStateBuilder<TContext>(TContext dbContext) : IDataStateBuilder<TContext> where TContext : DbContext
{
    private readonly TContext _dbContext = dbContext;

    public IDataStateBuilder<TContext> Add<TEntity>(IFixture fixture) where TEntity : class
        => Add<TEntity>(fixture, null!);

    public IDataStateBuilder<TContext> Add<TEntity>(IFixture fixture, Action<TEntity>? entityBuilder) where TEntity : class
    {
        var entity = fixture.Create<TEntity>()
            ?? throw new CrucibleTestSetupException($"The test fixture can't create entity of type {typeof(TEntity)}");

        entityBuilder?.Invoke(entity);
        _dbContext.Add(entity);

        return this;
    }

    public IDataStateBuilder<TContext> Add<TEntity>(TEntity entity, Action<TEntity>? entityBuilder = null) where TEntity : class
    {
        entityBuilder?.Invoke(entity);
        _dbContext.Add(entity);
        return this;
    }

    public IDataStateBuilder<TContext> AddRange<TEntity>(ICollection<TEntity> entities) where TEntity : class
    {
        foreach (var entity in entities)
            Add(entity);

        return this;
    }
}
