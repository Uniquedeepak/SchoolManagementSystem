namespace SMS.Application.DTOs.Fee
{
    public class FeeDemandDetailDto
    {
        public Guid Id { get; set; }
        public string FeeHead { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}