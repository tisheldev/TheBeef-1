using TheBeef.entities;
using TheBeef.Interfaces;
using TheBeef.Repository;
using TheBeef.Enums;
public sealed class AuthenticationService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IUserIdGenerator _ids; 

    public AuthenticationService(IUserRepository users, IPasswordHasher hasher, IUserIdGenerator ids)
    { _users = users; _hasher = hasher; _ids = ids; }

    public User Register(string username, string password, string name, MembershipType membership)
    {
        if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username required");
        if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Password required");

        username = username.Trim();
        if (_users.FindByUsername(username) is not null)
            throw new InvalidOperationException("Username already exists");

        var user = new User
        {
            Id = _ids.NewId(),            
            userName = username,          
            Name = name?.Trim() ?? "",
            Membership = membership,
            Wallet = 0,
            PasswordHash = _hasher.Hash(password) 
        };

        _users.Save(user);
        return user;
    }

    public User? SignIn(string username, string password)
    {
        var user = _users.FindByUsername(username.Trim());
        if (user is null) return null;
        return _hasher.Verify(password, user.PasswordHash) ? user : null;
    }
}