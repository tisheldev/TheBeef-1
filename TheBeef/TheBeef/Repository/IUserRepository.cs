using TheBeef.entities;
namespace TheBeef.Repository;

public interface IUserRepository
{
    void Save(User user);
    User GetById(string id);
    User? FindByUsername(string username);   

}