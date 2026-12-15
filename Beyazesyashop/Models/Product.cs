namespace Beyazesyashop.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;




public class Product
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string ProductName { get; set; } = "";

    public string? Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? DiscountPrice { get; set; }

    public int StockQuantity { get; set; }

    public string? Barcode { get; set; }

    public string? SKU { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public int BrandId { get; set; }

    public Brand? Brand { get; set; }

    public ICollection<ProductImage> ProductImages { get; set; }
        = new List<ProductImage>();

    public ICollection<ProductSpecification> Specifications { get; set; }
        = new List<ProductSpecification>();

    public ICollection<Review> Reviews { get; set; }
        = new List<Review>();

    public ICollection<Favorite> Favorites { get; set; }
        = new List<Favorite>();

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
