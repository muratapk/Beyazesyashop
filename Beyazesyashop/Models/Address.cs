namespace Beyazesyashop.Models;
using System.ComponentModel.DataAnnotations;


public class Address
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string AddressTitle { get; set; } = "";

    [Required]
    public string FullAddress { get; set; } = "";

    [Required, StringLength(50)]
    public string City { get; set; } = "";

    [StringLength(50)]
    public string? District { get; set; }

    [StringLength(10)]
    public string? PostalCode { get; set; }

    [StringLength(50)]
    public string Country { get; set; } = "Türkiye";

    public bool IsDefault { get; set; }

    public int UserId { get; set; }

    public ApplicationUser? User { get; set; }
}