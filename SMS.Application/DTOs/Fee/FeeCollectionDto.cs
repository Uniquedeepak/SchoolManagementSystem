namespace SMS.Application.DTOs.Fee
{
    public class FeeCollectionDto
    {
        public Guid Id { get; set; }

        public string ReceiptNo { get; set; } = string.Empty;

        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public DateTime PaidDate { get; set; }

        public decimal PaidAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FineAmount { get; set; }
        public decimal TotalAdjusted { get; set; }

        public string PaymentMode { get; set; } = string.Empty;

        public List<FeeCollectionDetailDto> Details { get; set; } = new();
    }
}