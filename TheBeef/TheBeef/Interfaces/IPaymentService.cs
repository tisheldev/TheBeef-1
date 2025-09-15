namespace TheBeef.Interfaces;

public interface IPaymentService
{
    int GetBalance(string userId);
    int Deposit(string userId, int amount); 
    int Charge(string userId, int amount);  
}