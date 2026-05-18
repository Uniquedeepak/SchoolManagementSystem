using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Domain.Extensions;

namespace SMS.Application.Services
{
    public class ClassService : IClassService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ClassService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        // ================= CREATE =================
        public async Task<ClassDto> CreateAsync(ClassDto dto)
        {
            var entity = _mapper.Map<ClassRoom>(dto);
            entity.Id = Guid.NewGuid();

            await _uow.Repository<ClassRoom>().AddAsync(entity);
            await _uow.CommitAsync();

            return _mapper.Map<ClassDto>(entity);
        }

        // ================= GET ALL =================
        public async Task<List<ClassDto>> GetAllAsync(
            string? sortBy = null,
            string sortOrder = "asc")
        {
            var result = await _uow.Repository<ClassRoom>()
                .Query()
                .AsNoTracking()
                .Include(x => x.ClassMaster)
                .Include(x => x.Section)
                .Include(x => x.Stream)
                .Include(x => x.AcademicSession)
                .ApplySorting(sortBy,sortOrder)
                .ProjectTo<ClassDto>(
                    _mapper.ConfigurationProvider)
                .ToListAsync();

            return result.OrderBy(x => x.DisplayOrder).ToList();
        }

        // ================= GET BY ID =================
        public async Task<ClassDto?> GetByIdAsync(Guid id)
        {
            var entity = await _uow.Repository<ClassRoom>()
                .Query()
                .Include(x => x.ClassMaster)
                .Include(x => x.Section)
                .Include(x => x.Stream)
                .Include(x => x.AcademicSession)
                .FirstOrDefaultAsync(x => x.Id == id);

            return entity == null ? null : _mapper.Map<ClassDto>(entity);
        }

        // ================= UPDATE =================
        public async Task<ClassDto?> UpdateAsync(Guid id, ClassDto dto)
        {
            var entity = await _uow.Repository<ClassRoom>()
                .Query()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                return null;

            _mapper.Map(dto, entity);

            await _uow.CommitAsync();

            return _mapper.Map<ClassDto>(entity);
        }

        // ================= DELETE =================
        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _uow.Repository<ClassRoom>()
                .Query()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                return false;

            _uow.Repository<ClassRoom>().Remove(entity);
            await _uow.CommitAsync();

            return true;
        }

        // ================= BUSINESS =================
        public Task<bool> AssignTeacherAsync(Guid classRoomId, Guid teacherId)
        {
            throw new NotImplementedException();
        }

        public async Task<int> GetStudentCountAsync(Guid classRoomId)
        {
            return await _uow.Repository<Student>()
                .Query()
                .CountAsync(x => x.ClassRoomId == classRoomId);
        }

        public Task<List<ClassDto>> GetBySessionAsync(Guid academicSessionId)
        {
            throw new NotImplementedException();
        }

        public Task<List<ClassDto>> GetBySectionAsync(Guid sectionId)
        {
            throw new NotImplementedException();
        }
    }
}