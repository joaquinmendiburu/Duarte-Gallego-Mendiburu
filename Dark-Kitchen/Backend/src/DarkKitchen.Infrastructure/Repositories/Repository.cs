using System.Linq.Expressions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.Infrastructure.Repositories;

public sealed class Repository<TEntity>(DbContext context) : IRepository<TEntity>
    where TEntity : class
{
    private readonly DbSet<TEntity> _entities = context.Set<TEntity>();

    public bool Exist(Expression<Func<TEntity, bool>> predicate)
    {
        return _entities.Any(predicate);
    }

    public TEntity Add(TEntity entity)
    {
        var added = _entities.Add(entity);
        context.SaveChanges();
        return added.Entity;
    }

    public List<TEntity> GetAll(Expression<Func<TEntity, bool>>? predicate = null, params Expression<Func<TEntity, object>>[] includes)
    {
        var query = includes.Aggregate(_entities.AsNoTracking().AsQueryable(), (current, include) => current.Include(include));
        return predicate is null ? query.ToList() : query.Where(predicate).ToList();
    }

    public List<TEntity> GetAll<TInclude, TThenInclude>(
        Expression<Func<TEntity, bool>>? predicate,
        Expression<Func<TEntity, IEnumerable<TInclude>>> include,
        Expression<Func<TInclude, TThenInclude>> thenInclude)
        where TInclude : class
        where TThenInclude : class
    {
        var query = _entities.AsNoTracking().Include(include).ThenInclude(thenInclude);
        return predicate is null ? query.ToList() : query.Where(predicate).ToList();
    }

    public TEntity Get(Expression<Func<TEntity, bool>> predicate, params Expression<Func<TEntity, object>>[] includes)
    {
        var query = includes.Aggregate(_entities.AsQueryable(), (current, include) => current.Include(include));
        var entity = query.FirstOrDefault(predicate);
        return entity is null ? throw new EntityNotFoundException($"Entity {typeof(TEntity).Name} not found") : entity;
    }

    public void Update(TEntity entity)
    {
        _entities.Update(entity);
        context.SaveChanges();
    }

    public void Delete(TEntity entity)
    {
        _entities.Remove(entity);
        context.SaveChanges();
    }
}
