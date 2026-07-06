namespace Zumbo.Entity;

public class EUser
{
    public required string Username { get; set; }

    public required string Password { get; set; }

    public required string Mail { get; set; }
    public required bool IsActive { get; set; }
}