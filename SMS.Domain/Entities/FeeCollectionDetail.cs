using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class FeeCollectionDetail
    {
        public Guid Id { get; set; }

        public Guid FeeCollectionId { get; set; }
        public FeeCollection FeeCollection { get; set; }

        public Guid FeeDemandId { get; set; }

        public string FeeHead { get; set; }

        public decimal PaidAmount { get; set; }
    }
}
