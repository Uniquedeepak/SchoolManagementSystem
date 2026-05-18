using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Repositories
{
    public class FeeCollectionRepository : Repository<FeeCollection>, IFeeCollectionRepository
    {
        public FeeCollectionRepository(SchoolDbContext context) : base(context)
        {
        }

        // ================= GET BY STUDENT =================
        public async Task<IEnumerable<FeeCollection>> GetByStudentIdAsync(Guid studentId)
        {
            return await _context.FeeCollections
                .AsNoTracking()
                .Include(x => x.Student)
                .Include(x => x.Details)
                .Where(x => x.StudentId == studentId)
                .OrderByDescending(x => x.PaidDate)
                .ToListAsync();
        }

        // ================= GET BY RECEIPT =================
        public async Task<FeeCollection?> GetByReceiptNoAsync(string receiptNo)
        {
            return await _context.FeeCollections
                .AsNoTracking()
                .Include(x => x.Student)
                .Include(x => x.Details)
                .FirstOrDefaultAsync(x => x.ReceiptNo == receiptNo);
        }
    }
}