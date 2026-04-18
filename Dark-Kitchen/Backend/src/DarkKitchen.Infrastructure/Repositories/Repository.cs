using System.Linq.Expressions;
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

    public List<TEntity> GetAll(Expression<Func<TEntity, bool>>? predicate = null)
    {
        if (predicate is null)
        {
            return _entities.ToList();
        }

        return _entities.Where(predicate).ToList();
    }
}
