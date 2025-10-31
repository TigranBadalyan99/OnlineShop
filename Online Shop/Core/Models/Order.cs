namespace Core.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
        
    // Relationships
    public int UserId { get; set; }
    public User? User { get; set; }
    
    public virtual ICollection<OrderItem>? OrderItems { get; set; }  // ✅ Fixed type

    
    //public ICollection<User>? OrderItems { get; set; }
}