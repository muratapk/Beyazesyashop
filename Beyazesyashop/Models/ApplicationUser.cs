namespace Beyazesyashop.Models;
using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.Identity;




public class ApplicationUser : IdentityUser<int>
{
    [StringLength(50)]
    public string? FirstName { get; set; }

    [StringLength(50)]
    public string? LastName { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public ICollection<Address> Addresses { get; set; }
        = new List<Address>();

    public ICollection<Cart> Carts { get; set; }
        = new List<Cart>();

    public ICollection<Order> Orders { get; set; }
        = new List<Order>();

    public ICollection<Review> Reviews { get; set; }
        = new List<Review>();

    public ICollection<Favorite> Favorites { get; set; }
        = new List<Favorite>();
}