namespace SMS.Application.DTOs.Fee
{
    public class FeeDemandDto
    {
        public Guid Id { get; set; }

        public string StudentName { get; set; } = string.Empty;
        public string StudentClass { get; set; } = string.Empty;

        public DateTime Month { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal ConcessionAmount { get; set; }
        public decimal LateFee { get; set; }
        public decimal NetPayable { get; set; }

        public bool IsPaid { get; set; }
        public DateTime DueDate { get; set; }

        public List<FeeDemandDetailDto> Details { get; set; } = new();
    }
}