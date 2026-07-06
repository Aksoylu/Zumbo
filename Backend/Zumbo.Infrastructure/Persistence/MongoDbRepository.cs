using System.Linq.Expressions;
using System.Reflection;
using MongoDB.Driver;
using Zumbo.Infrastructure.Interfaces;

namespace Zumbo.Infrastructure.Persistence;

public class MongoDbRepository<T>: IMongoDbRepository <T>
{
    private readonly IMongoCollection<T> _entityCollection;
    
    public MongoDbRepository(IMongoDbService mongoDbService, string collectionName)
    {
        _entityCollection = mongoDbService.GetCollection<T>(collectionName);
    }

    public void Delete(T entity)
    {
        _entityCollection.DeleteOne(entity => entity.Equals(entity));
    }

    
    public List<T> ListByFilter(
        Expression<Func<T, bool>>? filter = null,
        Expression<Func<T, object>>? orderBy = null,
        int page = 1,
        int pageSize = 20
        )
    {
        filter ??= _ => true;
        var query = _entityCollection.Find(filter);

        if (orderBy != null)
        {
            query = query.SortBy(orderBy);
        }

        List<T> items =  query
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToList();

        return items;
    }
}