using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Fee
{
    public class FeeRuleDto
    {
        public Guid Id { get; set; }

        public FeeRuleType RuleType { get; set; }

        public int? MonthInterval { get; set; }

        public bool IsActive { get; set; }

        public List<FeeRuleMonthDto> Months { get; set; } = new();
    }

    public class FeeRuleMonthDto
    {
        public Guid Id { get; set; }

        public Month Month { get; set; }
    }
}