using SMS.Domain.Enums;

namespace SMS.Domain.Entities
{
    public class FeeRuleMonth
    {
        public Guid Id { get; set; }

        public Guid FeeRuleId { get; set; }
        public FeeRule FeeRule { get; set; } = null!;

        public Month Month { get; set; }
    }
}