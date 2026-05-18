using SMS.Application.DTOs;

namespace SMS.Application.Interfaces
{
    public interface IClassService
    {
        // ================= QUERY =================

        Task<ClassDto?> GetByIdAsync(Guid id);

        Task<List<ClassDto>> GetAllAsync(string? sortBy = null,string sortOrder = "asc");

        Task<List<ClassDto>> GetBySessionAsync(Guid academicSessionId);

        Task<List<ClassDto>> GetBySectionAsync(Guid sectionId);

        // ================= COMMAND =================

        Task<ClassDto> CreateAsync(ClassDto dto);

        Task<ClassDto> UpdateAsync(Guid id, ClassDto dto);

        Task<bool> DeleteAsync(Guid id);

        // ================= BUSINESS =================

        Task<bool> AssignTeacherAsync(Guid classRoomId, Guid teacherId);

        Task<int> GetStudentCountAsync(Guid classRoomId);
    }
}