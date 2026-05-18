namespace SMS.Application.DTOs
{
    public class ClassDto
    {
        public Guid Id { get; set; }

        // ================= CLASS =================

        public Guid ClassMasterId { get; set; }

        public string ClassName { get; set; } = string.Empty;

        // ================= SECTION =================

        public Guid SectionId { get; set; }

        public string SectionName { get; set; } = string.Empty;

        // ================= STREAM =================

        public Guid? StreamId { get; set; }

        public string? StreamName { get; set; }

        // ================= SESSION =================

        public Guid AcademicSessionId { get; set; }

        public string AcademicSessionName { get; set; } = string.Empty;

        // ================= META =================

        public string DisplayName { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
    }
}