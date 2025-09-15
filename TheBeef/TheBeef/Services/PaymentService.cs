using TheBeef.Interfaces;
using TheBeef.Repository;

namespace TheBeef.Services;

public class PaymentService : IPaymentService
{
    private readonly IUserRepository _users;

    public PaymentService(IUserRepository users)
    {
        _users = users ?? throw new ArgumentNullException(nameof(users));
    }

    public int GetBalance(string userId)
    {
        var user = _users.GetById(userId);
        return user.Wallet;
    }

    public int Deposit(string userId, int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), amount, "Amount must be greater than zero."); 
        var user = _users.GetById(userId);
        checked
        {
            user.Wallet += amount;
        }
        _users.Save(user);
        return user.Wallet;
    }
    public int Charge(string userId, int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), amount, "Amount must be greater than zero.");
        var user = _users.GetById(userId);
        if (user.Wallet < amount)
        {
            throw new InvalidOperationException("Payment failed not enough balance");
        }
        user.Wallet -= amount;
        _users.Save(user);
        return user.Wallet;
    }
}