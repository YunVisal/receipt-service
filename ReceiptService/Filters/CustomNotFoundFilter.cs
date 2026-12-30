using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ReceiptService.Constants;
using ReceiptService.Models.DTOs.Base;

namespace ReceiptService.Filters;

public class CustomNotFoundFilter : IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        int? statusCode = context.Result switch
        {
            NotFoundResult => StatusCodes.Status404NotFound,
            StatusCodeResult sc => sc.StatusCode,
            ObjectResult obj => obj.StatusCode,
            _ => null
        };

        if (statusCode != StatusCodes.Status404NotFound)
        {
            return;
        }
        
        string? customMessage = context.Result is ObjectResult objectResult
            ? objectResult.Value as string
            : null;

        var response = new BaseResponseDto
        {
            Code = ResponseCode.NotFound,
            Message = customMessage
        };
        
        context.Result = new NotFoundObjectResult(response)
        {
            StatusCode = StatusCodes.Status404NotFound
        };
    }

    public void OnResultExecuted(ResultExecutedContext context)
    { }
}