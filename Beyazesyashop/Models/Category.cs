using System.ComponentModel.DataAnnotations;

namespace Beyazesyashop.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string CategoryName { get; set; } = "";

        public int? ParentCategoryId { get; set; }

        public Category? ParentCategory { get; set; }

        public ICollection<Category> SubCategories { get; set; }
            = new List<Category>();

        public ICollection<Product> Products { get; set; }
            = new List<Product>();

        public bool IsActive { get; set; } = true;
    }
}
