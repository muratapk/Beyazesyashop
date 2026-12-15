namespace Beyazesyashop.Models;
using System.ComponentModel.DataAnnotations;



public class ProductSpecification
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string SpecificationName { get; set; } = "";

    [Required, StringLength(250)]
    public string SpecificationValue { get; set; } = "";

    public int ProductId { get; set; }

    public Product? Product { get; set; }
}