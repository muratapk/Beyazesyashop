using System.ComponentModel.DataAnnotations;

namespace Beyazesyashop.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string CategoryName { get; set; } = "";

        public int? ParentCategoryId { get; set; }

        [ScaffoldColumn(false)]
        public Category? ParentCategory { get; set; }
        [ScaffoldColumn(false)]

        public ICollection<Category> SubCategories { get; set; }
            = new List<Category>();
        [ScaffoldColumn(false)]
        public ICollection<Product> Products { get; set; }
            = new List<Product>();

        public bool IsActive { get; set; } = true;
    }
}
