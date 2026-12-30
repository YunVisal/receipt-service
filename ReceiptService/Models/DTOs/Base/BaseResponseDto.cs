namespace ReceiptService.Models.DTOs.Base;

public class BaseResponseDto
{
    public string Code { get; set; }
    public string Message { get; set; }
    public object Data { get; set; }
    public string TraceId { get; set; } = Guid.NewGuid().ToString();
    public DateTime TimeStamp { get; set; } =  DateTime.UtcNow;
}