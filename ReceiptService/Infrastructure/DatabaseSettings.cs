namespace ReceiptService.Infrastructure;

public class DatabaseSettings
{
    public string Server { get; set; }
    public string Name { get; set; }
    public string UserId { get; set; }
    public string Password { get; set; }
    public bool TrustServerCertificate { get; set; }
}