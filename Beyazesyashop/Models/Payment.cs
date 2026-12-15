namespace Beyazesyashop.Models;
using System.ComponentModel.DataAnnotations.Schema;

public class Payment
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public Order? Order { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public PaymentStatus Status { get; set; }
        = PaymentStatus.Pending;

    public string? TransactionId { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
}

public enum PaymentMethod
{
    CreditCard,
    DebitCard,
    BankTransfer,
    CashOnDelivery
}

public enum PaymentStatus
{
    Pending,
    Successful,
    Failed,
    Refunded
}