using System.ComponentModel.DataAnnotations;

namespace SMS.Domain.Entities
{
    public class FeeStructure: BaseEntity
    {
        // ================= CLASS =================

        [Required]
        public Guid ClassRoomId { get; set; }

        public ClassRoom? ClassRoom { get; set; } = null!;

        // ================= FEE TYPE =================

        public Guid FeeTypeId { get; set; }
        public FeeType? FeeType { get; set; } = null!;

        // ================= AMOUNT =================
        [Range(0, 9999999)]
        public decimal Amount { get; set; }

        // ================= FREQUENCY (LOOKUP TABLE) =================

        public int FeeFrequencyId { get; set; }
        public FeeFrequency? FeeFrequency { get; set; } = null!;

        // =====================================================
        // OPTIONAL SETTINGS
        // =====================================================

        public bool IsOptional { get; set; } = false;

        public bool IsRefundable { get; set; } = false;

        public bool IsActive { get; set; } = true;

        [MaxLength(500)]
        public string? Description { get; set; }


        // ================= RULE ENGINE =================

        public ICollection<FeeRule> Rules { get; set; } = new List<FeeRule>();
    }
}