using SMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Application.Services
{
    public class LateFeeEngine
    {
        public decimal CalculateLateFee(DateTime dueDate, DateTime paymentDate, decimal amount, LateFeeRule rule)
        {
            if (paymentDate <= dueDate.AddDays(rule.GraceDays))
                return 0;

            var lateDays = (paymentDate - dueDate.AddDays(rule.GraceDays)).Days;

            decimal penalty = 0;

            if (rule.IsPercentage)
            {
                penalty = (amount * rule.DailyPenalty / 100) * lateDays;
            }
            else
            {
                penalty = rule.DailyPenalty * lateDays;
            }

            return Math.Min(penalty, rule.MaxPenalty);
        }
    }
}
