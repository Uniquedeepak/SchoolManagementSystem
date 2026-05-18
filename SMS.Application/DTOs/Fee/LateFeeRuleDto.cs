namespace SMS.Application.DTOs.Fee
{
    public class LateFeeRuleDto
    {
        public Guid Id { get; set; }

        public int GraceDays { get; set; }
        public decimal DailyPenalty { get; set; }
        public decimal MaxPenalty { get; set; }

        public bool IsPercentage { get; set; }
    }
}