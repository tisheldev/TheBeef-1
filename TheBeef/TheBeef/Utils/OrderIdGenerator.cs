using TheBeef.Interfaces;
namespace TheBeef.Utils;

public class OrderIdGenerator: IOrderIdGenerator
{
    public string NewId() => "o_" + Guid.NewGuid().ToString("N");

}