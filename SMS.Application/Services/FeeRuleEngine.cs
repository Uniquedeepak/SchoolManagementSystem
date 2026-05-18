using SMS.Domain.Entities;

namespace SMS.Application.Services
{
    public class FeeRuleEngine
    {
        // ================= PUBLIC ENTRY POINT =================

        public bool IsApplicable(FeeStructure fee, DateTime date)
        {
            return Evaluate(fee, date);
        }

        // ================= CORE LOGIC =================

        private bool Evaluate(FeeStructure fee, DateTime date)
        {
            // ================= RULE-BASED SYSTEM (PRIMARY) =================

            if (fee.Rules != null && fee.Rules.Any(r => r.IsActive))
            {
                foreach (var rule in fee.Rules.Where(r => r.IsActive))
                {
                    // Monthly
                    if (rule.RuleType == SMS.Domain.Enums.FeeRuleType.Monthly)
                        return true;

                    // Interval (e.g. every 3 months)
                    if (rule.RuleType == SMS.Domain.Enums.FeeRuleType.Interval)
                    {
                        if (rule.MonthInterval.HasValue)
                            return date.Month % rule.MonthInterval.Value == 0;
                    }

                    // Fixed months
                    if (rule.RuleType == SMS.Domain.Enums.FeeRuleType.FixedMonths)
                    {
                        if (rule.Months != null &&
                            rule.Months.Any(m => m.Month == (SMS.Domain.Enums.Month)date.Month))
                            return true;
                    }

                    // Once (April)
                    if (rule.RuleType == SMS.Domain.Enums.FeeRuleType.Once)
                    {
                        return date.Month == 4;
                    }

                    // Custom (future JSON rules)
                    if (rule.RuleType == SMS.Domain.Enums.FeeRuleType.Custom)
                    {
                        continue;
                    }
                }

                return false;
            }

            // ================= FALLBACK: FEE FREQUENCY =================

            var freq = fee.FeeFrequency;

            if (freq == null)
                return false;

            return freq.Id switch
            {
                1 => true,                         // Monthly
                2 => date.Month % 3 == 0,          // Quarterly
                3 => date.Month % 6 == 0,          // Half-yearly
                4 => date.Month == 4,              // Yearly
                _ => false
            };
        }
    }
}