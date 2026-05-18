using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class StudentTransport
    {
        public Guid Id { get; set; }

        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        public Guid TransportRouteId { get; set; }
        public TransportRoute TransportRoute { get; set; }

        public decimal MonthlyFee { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
