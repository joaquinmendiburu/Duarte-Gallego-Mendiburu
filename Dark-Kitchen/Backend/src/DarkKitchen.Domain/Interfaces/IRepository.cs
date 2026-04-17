using System.Linq.Expressions;

namespace DarkKitchen.Domain.Interfaces;

public interface IRepository<TEntity>
    where TEntity : class
{
    bool Exist(Expression<Func<TEntity, bool>> expression);

    TEntity Add(TEntity entity);
}
