using MongoDB.Driver;

namespace Zumbo.Infrastructure.Interfaces;

public interface IMongoDbService
{
    IMongoCollection<T> GetCollection<T>(string collectionName);
}