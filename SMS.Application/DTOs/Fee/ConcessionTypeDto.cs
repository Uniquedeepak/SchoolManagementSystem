namespace SMS.Application.DTOs.Fee
{
    public class ConcessionTypeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Percentage { get; set; }
        public bool IsActive { get; set; }
    }
}