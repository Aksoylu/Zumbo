using Microsoft.AspNetCore.Mvc;
using Zumbo.DTOs;
using Zumbo.Infrastructure.Persistence;

namespace Zumbo.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    [HttpPost("Login")]
    public async Task<LoginResponse> Login([FromBody] LoginRequest request)
    {
        
        return new LoginResponse();
    }
}