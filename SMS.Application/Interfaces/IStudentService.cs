using SMS.Application.DTOs.Student;

namespace SMS.Application.Interfaces
{
    public interface IStudentService
    {
        // ================= QUERY =================

        Task<StudentDto?> GetByIdAsync(Guid id);

        Task<StudentDto?> GetStudentProfileAsync(Guid id);

        Task<List<StudentDto>> GetAllAsync();

        Task<List<StudentDto>> GetByClassRoomAsync(Guid classRoomId);

        // ================= COMMAND =================

        Task<StudentDto> CreateAsync(StudentDto dto);

        Task<StudentDto> UpdateAsync(Guid id, StudentDto dto);

        Task<bool> DeleteAsync(Guid id);

        // ================= BUSINESS =================

        Task<string> GenerateAdmissionNoAsync();

        Task<bool> PromoteStudentAsync(Guid studentId, Guid newClassRoomId);
    }
}