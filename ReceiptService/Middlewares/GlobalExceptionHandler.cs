using Microsoft.AspNetCore.Diagnostics;
using ReceiptService.Constants;
using ReceiptService.Models.DTOs.Base;

namespace ReceiptService.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var response = new BaseResponseDto
        {
            Code = ResponseCode.InternalError,
            Message = "An unexpected error occurred. Please try again later."
        };

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        httpContext.Response.ContentType = "application/json";
        
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
        return true;
    }
}