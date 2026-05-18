namespace SMS.Application.DTOs.Fee
{
    public class FeeCollectionDetailDto
    {
        public Guid Id { get; set; }
        public Guid FeeDemandId { get; set; }

        public string FeeHead { get; set; } = string.Empty;
        public decimal PaidAmount { get; set; }
    }
}