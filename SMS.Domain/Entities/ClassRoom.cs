using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    // =========================================================
    // CLASS ROOM
    // =========================================================
    // Represents:
    // "Class 10 - Section A - Science - Session 2025-26"
    // =========================================================

    [Index(
        nameof(ClassMasterId),
        nameof(SectionId),
        nameof(StreamId),
        nameof(AcademicSessionId),
        IsUnique = true)]
    public class ClassRoom : BaseEntity
    {
        // ================= CLASS =================

        [Required]
        public Guid ClassMasterId { get; set; }

        public ClassMaster ClassMaster { get; set; } = null!;

        // ================= SECTION =================

        [Required]
        public Guid SectionId { get; set; }

        public Section Section { get; set; } = null!;

        // ================= STREAM =================

        public Guid? StreamId { get; set; }

        public ClassStream? Stream { get; set; }

        // ================= SESSION =================

        [Required]
        public Guid AcademicSessionId { get; set; }

        public AcademicSession AcademicSession { get; set; } = null!;

        // ================= DISPLAY =================

        [Required, MaxLength(100)]
        public string DisplayName { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public bool IsActive { get; set; } = true;

        // ================= NAVIGATION =================

        public ICollection<Student> Students { get; set; } = new List<Student>();

        public ICollection<FeeStructure> FeeStructures { get; set; } = new List<FeeStructure>();
    }
}
