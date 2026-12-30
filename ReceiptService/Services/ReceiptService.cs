using System.Security.Cryptography;
using ReceiptService.Entities;
using ReceiptService.Models.DTOs;
using ReceiptService.Repositories;

namespace ReceiptService.Services;

public interface IReceiptService
{
    Task<Receipt?> GetReceipt(string receiptNumber);
    Task<Receipt?> CreateReceipt(CreateReceiptRequestDto dto);
}

public class ReceiptService : IReceiptService
{
    private readonly IReceiptRepository _repository;
    
    public ReceiptService(IReceiptRepository repository)
    {
        _repository = repository;
    }

    public Task<Receipt?> GetReceipt(string receiptNumber)
    {
        return _repository.GetReceipt(receiptNumber);
    }

    public async Task<Receipt?> CreateReceipt(CreateReceiptRequestDto dto)
    {
        var receipt = new Receipt
        {
            MerchantId = dto.MerchantId,
            TransactionRef = dto.TransactionRef,
            Amount = dto.Amount,
            PaymentGateway = dto.PaymentGateway,
            PaymentMethod = dto.PaymentMethod,
            CreatedUser = "SYSTEM",
            ModifiedUser = "SYSTEM",
            IsDeleted = false
        };
        receipt.ReceiptNumber = GenerateReceiptNumber();
        await _repository.CreateReceipt(receipt);
        return receipt;
    }
    
    private string GenerateReceiptNumber(string prefix = "RCP")
    {
        var randomPart = RandomNumberGenerator.GetHexString(6, lowercase: false);
        return $"{prefix}-{randomPart}";
    }
}