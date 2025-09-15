using TheBeef.entities;
namespace TheBeef.Repository;
public sealed class JsonUserRepository
    : JsonRepositoryBase<User, string>, IUserRepository
{
    public JsonUserRepository(string path) : base(path, u => u.Id) { }
    public void Save(User user) => Upsert(user);
    public User GetById(string id) => GetCore(id);

    public User? FindByUsername(string username)
        => ReadAllValues().FirstOrDefault(u => u.userName == username);
}