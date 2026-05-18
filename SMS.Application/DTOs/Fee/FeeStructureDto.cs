namespace SMS.Application.DTOs.Fee
{
    public class FeeStructureDto
    {
        public Guid Id { get; set; }

        // ================= CLASS ROOM =================

        public Guid ClassRoomId { get; set; }

        public string ClassName { get; set; } = string.Empty;

        public string SectionName { get; set; } = string.Empty;

        public string? StreamName { get; set; }

        public string AcademicSessionName { get; set; } = string.Empty;

        // ================= FEE TYPE =================

        public Guid FeeTypeId { get; set; }

        public string FeeTypeName { get; set; } = string.Empty;

        // ================= AMOUNT =================

        public decimal Amount { get; set; }

        public bool IsOptional { get; set; }

        public bool IsRefundable { get; set; }

        public bool IsActive { get; set; }

        // ================= RULE SYSTEM =================

        public List<FeeRuleDto> Rules { get; set; } = new();
    }
}