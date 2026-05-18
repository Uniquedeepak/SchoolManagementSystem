namespace SMS.Application.DTOs.Fee
{
    public class StudentConcessionDto
    {
        public Guid Id { get; set; }

        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public Guid ConcessionTypeId { get; set; }
        public string ConcessionName { get; set; } = string.Empty;

        public decimal? OverridePercentage { get; set; }

        public bool IsActive { get; set; }
    }
}