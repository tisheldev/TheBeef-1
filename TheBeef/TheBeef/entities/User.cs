using TheBeef.Enums;
namespace TheBeef.entities;
public class User
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int Wallet { get; set; }
    public MembershipType Membership { get; set; }
    public string userName{ get; set; }
    public string PasswordHash  { get; set; }
}