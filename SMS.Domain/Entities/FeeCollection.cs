using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class FeeCollection
    {
        public Guid Id { get; set; }

        public string ReceiptNo { get; set; } = string.Empty;

        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        public DateTime PaidDate { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal FineAmount { get; set; }

        public decimal TotalAdjusted { get; set; }

        public string PaymentMode { get; set; } = "Cash"; // Cash, UPI, Card, Bank

        public ICollection<FeeCollectionDetail> Details { get; set; }
    }
}
