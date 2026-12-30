namespace ReceiptService.Entities;

public sealed class Receipt
{
    public int Id { get; set; }
    public string ReceiptNumber { get; set; }
    public int MerchantId { get; set; }
    public string TransactionRef { get; set; }
    public decimal Amount { get; set; }
    public string PaymentGateway { get; set; }
    public string PaymentMethod { get; set; }
    public bool IsDeleted { get; set; }
    public string CreatedUser { get; set; }
    public DateTime CreatedDateTime { get; set; }
    public string ModifiedUser { get; set; }
    public DateTime ModifiedDateTime { get; set; }
}