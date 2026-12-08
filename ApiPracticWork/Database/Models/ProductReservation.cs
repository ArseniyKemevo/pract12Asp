namespace ApiPracticWork.Database.Models;

public class ProductReservation
{
    public int Id { get; set; }
    public int UserId { get; set; }          
    public int ProductId { get; set; }       
    public int Quantity { get; set; }        
    public DateTime ReservedAt { get; set; } = DateTime.UtcNow; 
    public DateTime? CancelledAt { get; set; }                  
    public bool IsActive { get; set; } = true;                  

    public User User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}