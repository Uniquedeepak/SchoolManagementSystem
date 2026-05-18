using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Fee;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class FeeDemandController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _uow;

    public FeeDemandController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _uow.Repository<FeeDemand>()
            .Query()
            // ================= STUDENT =================
            .Include(x => x.Student)
                .ThenInclude(s => s.ClassRoom)
                    .ThenInclude(cr => cr.ClassMaster)

            .Include(x => x.Student)
                .ThenInclude(s => s.ClassRoom)
                    .ThenInclude(cr => cr.Section)

            .Include(x => x.Student)
                .ThenInclude(s => s.ClassRoom)
                    .ThenInclude(cr => cr.Stream)

            .Include(x => x.Student)
                .ThenInclude(s => s.ClassRoom)
                    .ThenInclude(cr => cr.AcademicSession)

            // ================= DETAILS =================
            .Include(x => x.Details)

            .AsNoTracking()
            .ToListAsync();

        var result = _mapper.Map<List<FeeDemandDto>>(data);

        return Ok(result);
    }

    [HttpGet("demands/{studentId}")]
    public async Task<IActionResult> GetDemandsbyStudent(Guid studentId)
    {
        var data = await _uow.Repository<FeeDemand>()
            .Query()
            // ================= STUDENT =================
            .Include(x => x.Student)
                .ThenInclude(s => s.ClassRoom)
                    .ThenInclude(cr => cr.ClassMaster)

            .Include(x => x.Student)
                .ThenInclude(s => s.ClassRoom)
                    .ThenInclude(cr => cr.Section)

            .Include(x => x.Student)
                .ThenInclude(s => s.ClassRoom)
                    .ThenInclude(cr => cr.Stream)

            .Include(x => x.Student)
                .ThenInclude(s => s.ClassRoom)
                    .ThenInclude(cr => cr.AcademicSession)

            // ================= DETAILS =================
            .Include(x => x.Details)

            .AsNoTracking()
            .Where(x=>x.StudentId== studentId)
            .OrderBy(x=>x.Month)
            .ToListAsync();

        var result = _mapper.Map<List<FeeDemandDto>>(data);

        return Ok(result);
    }
}