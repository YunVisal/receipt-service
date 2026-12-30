using ReceiptService.Entities;

namespace ReceiptService.Models.DTOs;

public sealed class GetReceiptResponseDto
{
    public string ReceiptNumber { get; set; }
    public int MerchantId { get; set; }
    public string TransactionRef { get; set; }
    public decimal Amount { get; set; }
    public string PaymentGateway { get; set; }
    public string PaymentMethod { get; set; }

    public static GetReceiptResponseDto FromRecipt(Receipt receipt)
    {
        return new GetReceiptResponseDto
        {
            ReceiptNumber = receipt.ReceiptNumber,
            MerchantId = receipt.MerchantId,
            TransactionRef = receipt.TransactionRef,
            Amount = receipt.Amount,
            PaymentGateway = receipt.PaymentGateway,
            PaymentMethod = receipt.PaymentMethod
        };
    }
}