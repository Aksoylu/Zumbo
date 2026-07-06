using System.Data;
using Zumbo.Entity;
using Zumbo.Infrastructure.Interfaces;
using Zumbo.Infrastructure.Persistence;
using Zumbo.Interfaces;

namespace Zumbo.Repository;

public class UserRepository: IUserRepository
{
   private readonly IMongoDbRepository<EUser> _userCollection;
   public UserRepository(IMongoDbRepository<EUser> userCollection)
   {
      _userCollection = userCollection;
   }

   public List<EUser> GetActiveUserList(string username)
   {
      List<EUser> activeUserList = _userCollection.ListByFilter(user => user.IsActive);
      return activeUserList;
   }

   public EUser FindUserByUsername(string username)
   {
      EUser? user = _userCollection.ListByFilter(user => user.Username == username).FirstOrDefault();
      if (user == null)
      {
         throw new DataException($"user {username} not found in database");
      }
      
      return user;
   }
   
   public void DeleteUser(EUser user)
   {
      _userCollection.Delete(user);
   }
}