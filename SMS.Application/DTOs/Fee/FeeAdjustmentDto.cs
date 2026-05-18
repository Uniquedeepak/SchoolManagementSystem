namespace SMS.Application.DTOs.Fee
{
    public class FeeAdjustmentDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }

        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public bool IsConsumed { get; set; }
    }
}