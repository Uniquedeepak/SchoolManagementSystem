using SMS.Domain.Enums;

namespace SMS.Domain.Entities
{
    public class FeeRule
    {
        public Guid Id { get; set; }

        public Guid FeeStructureId { get; set; }
        public FeeStructure FeeStructure { get; set; } = null!;

        // ================= RULE TYPE =================
        public FeeRuleType RuleType { get; set; }

        // ================= INTERVAL (e.g. 1, 3, 12 months) =================
        public int? MonthInterval { get; set; }

        // ================= FIXED MONTHS =================
        public ICollection<FeeRuleMonth> Months { get; set; } = new List<FeeRuleMonth>();

        // ================= OPTIONAL ADVANCED RULES =================
        public string? ConditionJson { get; set; }

        public bool IsActive { get; set; } = true;
    }
}