using System.ComponentModel.DataAnnotations;

namespace SMS.Domain.Entities
{
    public class StudentCategory : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public decimal DiscountPercentage { get; set; } // ⭐ ADD THIS

        // NAVIGATION
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}