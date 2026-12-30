using Dapper;
using Microsoft.Data.SqlClient;
using ReceiptService.Entities;
using ReceiptService.Infrastructure;

namespace ReceiptService.Repositories;

public interface IReceiptRepository
{
    Task<Receipt?> GetReceipt(string receiptNumber);
    Task CreateReceipt(Receipt receipt);
}

public class ReceiptRepository : IReceiptRepository
{
    private readonly IDatabaseConnectionFactory _databaseConnectionFactory;
    
    public ReceiptRepository(IDatabaseConnectionFactory connectionFactory)
    {
        _databaseConnectionFactory = connectionFactory;
    }

    public async Task<Receipt?> GetReceipt(string receiptNumber)
    {
        var sql = "SELECT * FROM dbo.Receipt WHERE ReceiptNumber = @receiptNumber";
        await using var connection = _databaseConnectionFactory.CreateConnection();
        var receipt = connection.QueryFirstOrDefault<Receipt>(sql, new { receiptNumber });
        return receipt;
    }

    public async Task CreateReceipt(Receipt receipt)
    {
        var sql =
            "INSERT INTO dbo.Receipt (ReceiptNumber, MerchantId, TransactionRef, Amount, PaymentGateway, PaymentMethod, CreatedUser, ModifiedUser, IsDeleted)";
        sql +=
            " VALUES(@ReceiptNumber, @MerchantId, @TransactionRef, @Amount, @PaymentGateway, @PaymentMethod, @CreatedUser, @ModifiedUser, @IsDeleted)";
        await using var connection = _databaseConnectionFactory.CreateConnection();
        await connection.ExecuteAsync(sql, receipt);
    }
}