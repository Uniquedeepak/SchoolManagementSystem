using SMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Application.Interfaces
{
    public interface IFeeCollectionRepository : IRepository<FeeCollection>
    {
        Task<IEnumerable<FeeCollection>> GetByStudentIdAsync(Guid studentId);
        Task<FeeCollection?> GetByReceiptNoAsync(string receiptNo);
    }
}
