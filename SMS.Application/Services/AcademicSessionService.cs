using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs;
using SMS.Application.DTOs.Student;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;

namespace SMS.Application.Services
{
    public class AcademicSessionService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public AcademicSessionService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<AcademicSessionDto> CreateAsync(AcademicSessionDto dto)
        {
            var entity = _mapper.Map<AcademicSession>(dto);
            entity.Id = Guid.NewGuid();

            await _uow.Repository<AcademicSession>().AddAsync(entity);
            await _uow.CommitAsync();

            return _mapper.Map<AcademicSessionDto>(entity);
        }

        public async Task<List<AcademicSessionDto>> GetAllAsync()
        {
            return await _uow.Repository<AcademicSession>()
                .Query()
                .ProjectTo<AcademicSessionDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<AcademicSessionDto?> GetByIdAsync(Guid id)
        {
            var entity = await _uow.Repository<AcademicSession>()
                .Query()
                .FirstOrDefaultAsync(x => x.Id == id);

            return entity == null ? null : _mapper.Map<AcademicSessionDto>(entity);
        }

        public async Task<AcademicSessionDto?> UpdateAsync(Guid id, AcademicSessionDto dto)
        {
            var entity = await _uow.Repository<AcademicSession>()
                .Query()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                return null;

            _mapper.Map(dto, entity);
            await _uow.CommitAsync();
            return _mapper.Map<AcademicSessionDto>(entity);
        }

        public async Task<bool> ActivateAsync(Guid id)
        {
            var sessions = await _uow.Repository<AcademicSession>()
                .Query()
                .ToListAsync();

            var targetExists = sessions.Any(x => x.Id == id);

            if (!targetExists)
                return false;

            foreach (var session in sessions)
            {
                session.IsActive = session.Id == id;
            }

            await _uow.CommitAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var session = await _uow.Repository<AcademicSession>()
                .Query()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (session == null)
                return false;

            _uow.Repository<AcademicSession>().Remove(session);
            await _uow.CommitAsync();

            return true;
        }

        public async Task<AcademicSessionDto?> GetActiveSessionAsync()
        {
            return await _uow.Repository<AcademicSession>()
                .Query()
                .Where(x => x.IsActive)
                .ProjectTo<AcademicSessionDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }
    }
}