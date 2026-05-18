using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class LateFeeRule
    {
        public Guid Id { get; set; }

        public int GraceDays { get; set; } = 0;

        public decimal DailyPenalty { get; set; }

        public decimal MaxPenalty { get; set; }

        public bool IsPercentage { get; set; } = false;
    }
}
