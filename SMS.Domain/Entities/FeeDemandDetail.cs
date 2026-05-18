using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class FeeDemandDetail
    {
        public Guid Id { get; set; }
        public Guid FeeDemandId { get; set; }

        public string FeeHead { get; set; }
        public decimal Amount { get; set; }

        public decimal DiscountAmount { get; set; }

        public Guid FeeTypeId { get; set; }
        public FeeType FeeType { get; set; } = null!;
    }
}
