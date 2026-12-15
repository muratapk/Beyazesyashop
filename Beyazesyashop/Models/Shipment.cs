namespace Beyazesyashop.Models;


public class Shipment
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public Order? Order { get; set; }

    public string? CargoCompany { get; set; }

    public string? TrackingNumber { get; set; }

    public ShipmentStatus Status { get; set; }
        = ShipmentStatus.Preparing;

    public DateTime? ShippedDate { get; set; }

    public DateTime? DeliveredDate { get; set; }
}

public enum ShipmentStatus
{
    Preparing,
    Shipped,
    InTransit,
    Delivered,
    Returned
}