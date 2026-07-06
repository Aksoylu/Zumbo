using System.Linq.Expressions;

namespace Zumbo.Infrastructure.Interfaces;

public interface IMongoDbRepository<T>
{
    void Delete(T entity);

    public List<T> ListByFilter(
        Expression<Func<T, bool>>? filter = null,
        Expression<Func<T, object>>? orderBy = null,
        int page = 1,
        int pageSize = 20
    );
}