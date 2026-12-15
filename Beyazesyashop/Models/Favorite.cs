namespace Beyazesyashop.Models;


public class Favorite
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public ApplicationUser? User { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}