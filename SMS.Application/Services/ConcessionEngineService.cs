using SMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Application.Services
{
    public class ConcessionEngineService
    {
        public decimal CalculateConcession(Student student, decimal baseAmount, List<StudentConcession> concessions)
        {
            decimal totalDiscount = 0;

            foreach (var concession in concessions.Where(x => x.IsActive))
            {
                var percent = concession.OverridePercentage
                               ?? concession.ConcessionType.Percentage;

                totalDiscount += (percent / 100m) * baseAmount;
            }

            // optional safety cap
            return Math.Min(totalDiscount, baseAmount);
        }
    }
}
