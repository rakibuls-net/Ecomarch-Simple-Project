using ECommerce.Models;

public class Cart
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }

    // Foreign Key
    public int UserId { get; set; }

    // Navigation Properties
    public virtual User User { get; set; }
    public virtual ICollection<CartItem> CartItems { get; set; }
}