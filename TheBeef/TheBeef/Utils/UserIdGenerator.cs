using TheBeef.Interfaces;
namespace TheBeef.Utils;

public sealed class UserIdGenerator : IUserIdGenerator
{
    private readonly string _prefix;
    public UserIdGenerator(string prefix = "u_")
    {
        _prefix = prefix;
    }

    public string NewId()
        => _prefix + Guid.NewGuid().ToString("N"); 
}

