using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.DTOs;
using SMS.Application.Interfaces;
using SMS.Application.Services;
using SMS.Domain.Entities;
using SMS.Shared.Constants;

[Authorize(Roles = Roles.Admin)]
[Route("api/session")]
[ApiController]
public class SessionController : ControllerBase
{
    private readonly AcademicSessionService _service;

    public SessionController(AcademicSessionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var session = await _service.GetAllAsync();
        return Ok(session);
    }


    [HttpPost]
    public async Task<IActionResult> Create(AcademicSessionDto model)
    {
        model.Id = Guid.NewGuid();

        var createdEntity = await _service.CreateAsync(model);

        return Ok(createdEntity);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, AcademicSessionDto dto)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing == null)
            return NotFound();

        var result = await _service.UpdateAsync(id, dto);
        return Ok(result);
    }

    [HttpPost("activate/{id}")]
    public async Task<IActionResult> Activate(Guid id)
    {
        var result = await _service.ActivateAsync(id);

        if (!result)
            return NotFound("Session not found");

        return Ok("Session Activated");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return Ok();
    }
}