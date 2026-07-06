using Zumbo.Entity;
using Zumbo.Interfaces;

namespace Zumbo.Services;

public class LoginService
{
    private readonly IUserRepository _userRepository;
    public LoginService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public bool Login(string username, string password)
    {
       EUser user = this._userRepository.FindUserByUsername(username);
       return (user.Password == password);
    }

    
}