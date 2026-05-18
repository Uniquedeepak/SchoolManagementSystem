using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class TransportRoute
    {
        public Guid Id { get; set; }
        public string RouteName { get; set; }
        public decimal MonthlyCharge { get; set; }
    }
}
