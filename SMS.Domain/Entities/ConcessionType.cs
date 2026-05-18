using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class ConcessionType
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;
        // e.g. SC/ST, Sibling, Staff, Merit

        public decimal Percentage { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
