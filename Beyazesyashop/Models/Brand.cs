using System.ComponentModel.DataAnnotations;

namespace Beyazesyashop.Models
{
    public class Brand
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string BrandName { get; set; } = "";

        public string? Description { get; set; }

        public string? LogoUrl { get; set; }

        public ICollection<Product> Products { get; set; }
            = new List<Product>();

        public bool IsActive { get; set; } = true;
    }
}
