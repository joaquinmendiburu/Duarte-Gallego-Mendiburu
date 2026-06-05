using System.Linq.Expressions;

namespace DarkKitchen.Domain.Interfaces;

public interface IRepository<TEntity>
    where TEntity : class
{
    bool Exist(Expression<Func<TEntity, bool>> expression);
    TEntity Add(TEntity entity);
    List<TEntity> GetAll(Expression<Func<TEntity, bool>>? predicate = null, params Expression<Func<TEntity, object>>[] includes);
    List<TEntity> GetAll<TInclude, TThenInclude>(
        Expression<Func<TEntity, bool>>? predicate,
        Expression<Func<TEntity, IEnumerable<TInclude>>> include,
        Expression<Func<TInclude, TThenInclude>> thenInclude)
        where TInclude : class
        where TThenInclude : class;
    TEntity Get(Expression<Func<TEntity, bool>> predicate, params Expression<Func<TEntity, object>>[] includes);
    void Update(TEntity entity);
    void Delete(TEntity entity);
}
