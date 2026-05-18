using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Services;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Shared.Constants;

namespace SMS.API.Controllers
{
    [Authorize(Roles = Roles.Accountant + "," + Roles.Admin)]
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiptController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly ReceiptPdfService _pdfService;

        public ReceiptController(IUnitOfWork uow, ReceiptPdfService pdfService)
        {
            _uow = uow;
            _pdfService = pdfService;
        }

        // ================= GET RECEIPT PDF =================
        [HttpGet("{receiptNo}")]
        public async Task<IActionResult> GetReceipt(string receiptNo, bool download = true)
        {
            var receipt = await _uow.Repository<FeeCollection>()
                .Query()
                .Include(x => x.Student)
                .FirstOrDefaultAsync(x => x.ReceiptNo == receiptNo);

            if (receipt == null)
                return NotFound("Receipt not found");

            var pdfBytes = _pdfService.Generate(
                receipt.ReceiptNo,
                receipt.Student.FullName ?? "Student",
                receipt.PaidAmount
            );

            var fileName = $"{receipt.ReceiptNo}.pdf";

            if (download)
            {
                return File(pdfBytes, "application/pdf", fileName);
            }

            return File(pdfBytes, "application/pdf");
        }

        // ================= PRINT PREVIEW =================
        [HttpGet("{receiptNo}/print")]
        public async Task<IActionResult> Print(string receiptNo)
        {
            var receipt = await _uow.Repository<FeeCollection>()
                .Query()
                .Include(x => x.Student)
                .FirstOrDefaultAsync(x => x.ReceiptNo == receiptNo);

            if (receipt == null)
                return NotFound();

            var pdfBytes = _pdfService.Generate(
                receipt.ReceiptNo,
                receipt.Student.FullName ?? "Student",
                receipt.PaidAmount
            );

            Response.Headers.Add("Content-Disposition", "inline; filename=receipt.pdf");

            return File(pdfBytes, "application/pdf");
        }
    }
}