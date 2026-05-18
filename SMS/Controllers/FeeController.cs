using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.DTOs;
using SMS.Application.Services;
using SMS.Shared.Constants;

namespace SMS.API.Controllers
{
    [Authorize(Roles = Roles.Accountant + "," + Roles.Admin)]
    [Route("api/[controller]")]
    [ApiController]
    public class FeeController : ControllerBase
    {
        private readonly FeeCollectionService _feeService;
        private readonly AuditService _audit;

        public FeeController(
            FeeCollectionService feeService,
            AuditService audit)
        {
            _feeService = feeService;
            _audit = audit;
        }

        [HttpPost("collect")]
        public async Task<IActionResult> Collect([FromBody] FeePaymentRequestDto model)
        {
            var receiptId = await _feeService.CollectFeeAsync(model);

            await _audit.LogAsync(
                "COLLECT_FEE",
                "FeeCollection",
                receiptId.ToString(),
                null,
                model
            );

            return Ok(new
            {
                ReceiptId = receiptId,
                Message = "Fee collected successfully"
            });
        }
    }
}