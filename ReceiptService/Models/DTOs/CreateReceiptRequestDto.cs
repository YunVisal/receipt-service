using System.ComponentModel.DataAnnotations;

namespace ReceiptService.Models.DTOs;

public class CreateReceiptRequestDto
{
    // TODO: To remove after auth server ready
    [Required]
    public int MerchantId { get; set; }
    // END TODO
    
    [Required]
    public string TransactionRef { get; set; }
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }
    [Required]
    public string PaymentGateway { get; set; }
    [Required]
    public string PaymentMethod { get; set; }
}