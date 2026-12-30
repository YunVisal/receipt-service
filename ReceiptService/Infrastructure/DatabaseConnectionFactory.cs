using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace ReceiptService.Infrastructure;

public interface IDatabaseConnectionFactory
{
    public SqlConnection CreateConnection();
}

public class DatabaseConnectionFactory : IDatabaseConnectionFactory
{
    private readonly string connectionString;

    public DatabaseConnectionFactory(IOptions<DatabaseSettings> options)
    {
        var dbSettings = options.Value;

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = dbSettings.Server,
            InitialCatalog = dbSettings.Name,
            Encrypt = true,
            TrustServerCertificate = dbSettings.TrustServerCertificate,
            UserID = dbSettings.UserId,
            Password = dbSettings.Password
        };
        connectionString = builder.ToString();
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(connectionString);
    }
}