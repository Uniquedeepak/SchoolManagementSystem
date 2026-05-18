using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class StudentConcession
    {
        public Guid Id { get; set; }

        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        public Guid ConcessionTypeId { get; set; }
        public ConcessionType ConcessionType { get; set; }

        public decimal? OverridePercentage { get; set; }
        // optional manual override

        public bool IsActive { get; set; } = true;
    }
}
