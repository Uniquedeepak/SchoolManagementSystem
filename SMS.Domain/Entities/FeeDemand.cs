using Microsoft.EntityFrameworkCore;

namespace SMS.Domain.Entities
{
    [Index(nameof(StudentId), nameof(Month), IsUnique = true)]
    public class FeeDemand : BaseEntity
    {
        public Guid StudentId { get; set; }

        // ✅ FIRST DAY OF MONTH (normalized)
        public DateTime Month { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal ConcessionAmount { get; set; }
        public decimal LateFee { get; set; }
        public decimal NetPayable { get; set; }

        public bool IsPaid { get; set; }
        public DateTime DueDate { get; set; }

        public Student? Student { get; set; }

        public List<FeeDemandDetail> Details { get; set; } = new();

        public Guid AcademicSessionId { get; set; }
        public AcademicSession AcademicSession { get; set; } = null!;
    }
}