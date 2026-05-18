using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Application.DTOs
{
    public class FeePaymentRequestDto
    {
        public Guid StudentId { get; set; }

        public decimal PaidAmount { get; set; }

        public string PaymentMode { get; set; }

        public List<FeePaymentItemDto> Items { get; set; }
    }

    public class FeePaymentItemDto
    {
        public Guid FeeDemandId { get; set; }

        public decimal Amount { get; set; }
    }
}
