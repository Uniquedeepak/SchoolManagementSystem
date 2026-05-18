using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class FeeAdjustment
    {
        public Guid Id { get; set; }

        public Guid StudentId { get; set; }

        public decimal Amount { get; set; }

        public string Type { get; set; }  // Advance, Waiver, Correction

        public string Reason { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public bool IsConsumed { get; set; } = false;
    }
}
