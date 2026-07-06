using Zumbo.Entity;
using Zumbo.Infrastructure.Interfaces;

namespace Zumbo.Interfaces;

public interface IUserRepository
{
    void DeleteUser(EUser entity);
    List<EUser> GetActiveUserList(string username);
    EUser FindUserByUsername(string username);
}