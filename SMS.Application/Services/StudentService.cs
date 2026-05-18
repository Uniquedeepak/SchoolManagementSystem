using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Student;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;

namespace SMS.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public StudentService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        // ================= ADMISSION NO =================
        public async Task<string> GenerateAdmissionNoAsync()
        {
            var last = await _uow.Repository<Student>()
                .Query()
                .AsNoTracking()
                .Where(x => x.AdmissionNo.StartsWith("ADM"))
                .OrderByDescending(x => x.AdmissionNo)
                .Select(x => x.AdmissionNo)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(last))
                return "ADM00001";

            var number = new string(last.SkipWhile(c => !char.IsDigit(c)).ToArray());

            if (!int.TryParse(number, out int value))
                value = 0;

            return $"ADM{(value + 1).ToString("D5")}";
        }

        // ================= GET =================
        public async Task<StudentDto?> GetByIdAsync(Guid id)
        {
            var student = await _uow.Repository<Student>()
                .Query()
                .AsNoTracking()
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.ClassMaster)
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.Section)
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.Stream)
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.AcademicSession)
                .Include(x => x.StudentTransport)
                    .ThenInclude(x => x.TransportRoute)
                .Include(x => x.FeeDemands)
                .Include(x => x.FeeCollections)
                .FirstOrDefaultAsync(x => x.Id == id);

            return student == null ? null : _mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto?> GetStudentProfileAsync(Guid id)
        {
            return await GetByIdAsync(id);
        }

        public async Task<List<StudentDto>> GetAllAsync()
        {
            return await _uow.Repository<Student>()
                .Query()
                .AsNoTracking()
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.ClassMaster)
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.Section)
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.Stream)
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.AcademicSession)
                .ProjectTo<StudentDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<List<StudentDto>> GetByClassRoomAsync(Guid classRoomId)
        {
            var student = await _uow.Repository<Student>()
                .Query()
                .AsNoTracking()
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.ClassMaster)
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.Section)
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.Stream)
                .Include(x => x.ClassRoom)
                    .ThenInclude(x => x.AcademicSession)
                .Include(x => x.StudentTransport)
                .Include(x => x.FeeDemands)
                .Include(x => x.FeeCollections)
                .Where(x => x.ClassRoomId == classRoomId).ToListAsync();

            return student == null ? null : _mapper.Map<List<StudentDto>>(student);
        }

        // ================= CREATE =================
        public async Task<StudentDto> CreateAsync(StudentDto dto)
        {
            var student = _mapper.Map<Student>(dto);

            student.Id = Guid.NewGuid();
            student.SetAdmissionNo(await GenerateAdmissionNoAsync());
            student.AdmissionDate = DateTime.UtcNow;

            await _uow.Repository<Student>().AddAsync(student);
            await _uow.CommitAsync();

            return _mapper.Map<StudentDto>(student);
        }

        // ================= UPDATE =================
        public async Task<StudentDto> UpdateAsync(Guid id, StudentDto dto)
        {
            var student = await _uow.Repository<Student>()
                .Query()
                .Include(x => x.StudentTransport)
                    .ThenInclude(x => x.TransportRoute)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (student == null)
                return null;

            // Map normal fields
            _mapper.Map(dto, student);

            // ================= TRANSPORT =================

            if (dto.TransportRouteId.HasValue)
            {
                // update existing
                if (student.StudentTransport != null)
                {
                    student.StudentTransport.TransportRouteId = dto.TransportRouteId.Value;
                    student.StudentTransport.MonthlyFee = dto.MonthlyTransportFee ?? 0;
                    student.StudentTransport.IsActive = true;
                }
                // create new
                else
                {
                    student.StudentTransport = new StudentTransport
                    {
                        StudentId = student.Id,
                        TransportRouteId = dto.TransportRouteId.Value,
                        MonthlyFee = dto.MonthlyTransportFee ?? 0,
                        IsActive = true
                    };
                }
            }
            else
            {
                // remove transport if unchecked
                if (student.StudentTransport != null)
                {
                    _uow.Repository<StudentTransport>()
                        .Remove(student.StudentTransport);
                }
            }

            await _uow.CommitAsync();

            return _mapper.Map<StudentDto>(student);
        }

        // ================= DELETE =================
        public async Task<bool> DeleteAsync(Guid id)
        {
            var student = await _uow.Repository<Student>()
                .Query()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (student == null)
                return false;

            _uow.Repository<Student>().Remove(student);
            await _uow.CommitAsync();

            return true;
        }

        // ================= PROMOTE =================
        public async Task<bool> PromoteStudentAsync(Guid studentId, Guid newClassRoomId)
        {
            var student = await _uow.Repository<Student>()
                .Query()
                .FirstOrDefaultAsync(x => x.Id == studentId);

            if (student == null)
                return false;

            student.ClassRoomId = newClassRoomId;

            await _uow.CommitAsync();
            return true;
        }

    }
}