using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Student
{
    public class StudentResponseDto
    {
        public Guid Id { get; set; }

        public string AdmissionNo { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string ClassName { get; set; } = string.Empty;

        public string Section { get; set; } = string.Empty;

        public string Stream { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}