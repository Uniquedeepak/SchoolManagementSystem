using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;

namespace SMS.Application.Services
{
    public class FeeCollectionService
    {
        private readonly IUnitOfWork _uow;

        public FeeCollectionService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Guid> CollectFeeAsync(FeePaymentRequestDto request)
        {
            await _uow.BeginTransactionAsync();

            try
            {
                var receiptNo = GenerateReceiptNo();

                var collection = new FeeCollection
                {
                    Id = Guid.NewGuid(),
                    ReceiptNo = receiptNo,
                    StudentId = request.StudentId,
                    PaidDate = DateTime.UtcNow,
                    PaidAmount = request.PaidAmount,
                    PaymentMode = request.PaymentMode,
                    Details = new List<FeeCollectionDetail>()
                };

                decimal remainingAmount = request.PaidAmount;

                foreach (var item in request.Items)
                {
                    var demand = await _uow.Repository<FeeDemand>()
                        .Query()
                        .FirstOrDefaultAsync(x => x.Id == item.FeeDemandId);

                    if (demand == null)
                        continue;

                    decimal payAmount = Math.Min(item.Amount, remainingAmount);

                    if (payAmount <= 0)
                        break;

                    // ================= UPDATE DEMAND =================
                    demand.NetPayable -= payAmount;

                    if (demand.NetPayable <= 0)
                    {
                        demand.NetPayable = 0;
                        demand.IsPaid = true;
                    }

                    // IMPORTANT:
                    // EF Core tracking handles update automatically
                    // NO UpdateAsync needed

                    // ================= COLLECTION DETAIL =================
                    collection.Details.Add(new FeeCollectionDetail
                    {
                        Id = Guid.NewGuid(),
                        FeeDemandId = demand.Id,
                        FeeHead = "Fee Payment",
                        PaidAmount = payAmount
                    });

                    remainingAmount -= payAmount;
                }

                // ================= HANDLE ADVANCE PAYMENT =================
                if (remainingAmount > 0)
                {
                    var advance = new FeeAdjustment
                    {
                        Id = Guid.NewGuid(),
                        StudentId = request.StudentId,
                        Amount = remainingAmount,
                        Type = "Advance",
                        Reason = "Extra payment stored for future fees"
                    };

                    await _uow.Repository<FeeAdjustment>().AddAsync(advance);
                }

                // ================= SAVE COLLECTION =================
                await _uow.Repository<FeeCollection>().AddAsync(collection);

                // ================= COMMIT ALL =================
                await _uow.CommitAsync();

                return collection.Id;
            }
            catch
            {
                await _uow.RollbackAsync();
                throw;
            }
        }

        private string GenerateReceiptNo()
        {
            return "RCPT-" + DateTime.UtcNow.Ticks;
        }
    }
}