using System.ComponentModel.DataAnnotations;

namespace SMS.Domain.Entities
{
    public class AcademicSession : BaseEntity
    {
        [Required, MaxLength(20)]
        public string Name { get; set; } = string.Empty; // 2025-2026

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        // NAVIGATION

        public ICollection<ClassRoom> ClassRooms { get; set; } = new List<ClassRoom>();
    }
}