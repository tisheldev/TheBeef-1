using TheBeef.Enums;

namespace TheBeef.entities;

public class Order
{
    public string Id { get; set; }
    public string userId { get; set; }      
    public string tableId { get; set; }
    public List<Dish> Dishes { get; set; }
    
    public MembershipType MembershipAtOrder { get; set; }   
    public int totalPrice { get; set; } 
    public bool isPaid { get; set; }
}   