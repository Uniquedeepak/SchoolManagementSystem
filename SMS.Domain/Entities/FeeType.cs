using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class FeeType
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsOptional { get; set; }
    }
}
