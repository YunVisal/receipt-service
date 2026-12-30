using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReceiptService.Constants;
using ReceiptService.Models.DTOs;
using ReceiptService.Models.DTOs.Base;
using ReceiptService.Services;

namespace ReceiptService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiptController : ControllerBase
    {
        private readonly IReceiptService _receiptService;
        
        public ReceiptController(IReceiptService receiptService)
        {
            _receiptService = receiptService;
        }
        
        [HttpGet]
        public async Task<IActionResult> Get([Required] string receiptNumber)
        {
            var receipt = await _receiptService.GetReceipt(receiptNumber);
            var resDto = new BaseResponseDto();
            
            if (receipt == null)
            {
                return NotFound("Receipt not found");
            }

            resDto.Code = ResponseCode.Ok;
            resDto.Message = "Success";
            resDto.Data = GetReceiptResponseDto.FromRecipt(receipt);
            return Ok(resDto);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateReceiptRequestDto dto)
        {
            var receipt = await _receiptService.CreateReceipt(dto);
            var resDto = new BaseResponseDto
            {
                Code = ResponseCode.Ok,
                Message = "Receipt created successfully",
                Data = new CreateReceiptResponseDto
                {
                    ReceiptNumber = receipt.ReceiptNumber,
                }
            };
            return Ok(resDto);
        }
    }
}
