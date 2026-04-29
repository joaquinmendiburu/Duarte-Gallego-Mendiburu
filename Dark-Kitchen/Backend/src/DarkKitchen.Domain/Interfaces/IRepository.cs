using System.Linq.Expressions;

namespace DarkKitchen.Domain.Interfaces;

public interface IRepository<TEntity>
    where TEntity : class
{
    bool Exist(Expression<Func<TEntity, bool>> expression);
    TEntity Add(TEntity entity);
    List<TEntity> GetAll(Expression<Func<TEntity, bool>>? predicate = null, params Expression<Func<TEntity, object>>[] includes);
    TEntity Get(Expression<Func<TEntity, bool>> predicate, params Expression<Func<TEntity, object>>[] includes);
    void Update(TEntity entity);
    void Delete(TEntity entity);
}
