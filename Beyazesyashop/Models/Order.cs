using System.ComponentModel.DataAnnotations.Schema;
using Beyazesyashop.Models;



public class Order
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = "";

    public int UserId { get; set; }

    public ApplicationUser? User { get; set; }

    public int? AddressId { get; set; }

    public Address? Address { get; set; }

    public int? CouponId { get; set; }

    public Coupon? Coupon { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ShippingCost { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal GrandTotal { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();

    public ICollection<Payment> Payments { get; set; }
        = new List<Payment>();

    public ICollection<Shipment> Shipments { get; set; }
        = new List<Shipment>();
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Preparing,
    Shipped,
    Delivered,
    Cancelled,
    Returned
}