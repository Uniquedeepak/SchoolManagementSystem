using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.DTOs.Student;
using SMS.Application.Interfaces;
using SMS.Application.Services;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class StudentController : ControllerBase
{
    private readonly IStudentService _service;
    private readonly IWebHostEnvironment _env;

    public StudentController(IStudentService service, IWebHostEnvironment env)
    {
        _service = service;
        _env = env;
    }

    // ================= GET BY ID =================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _service.GetStudentProfileAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    // ================= GET BY ClassroomID =================
    [HttpGet("students/{classRoomId}")]
    public async Task<IActionResult> GetSTudentsByClassRoomId(Guid classRoomId)
    {
        var result = await _service.GetByClassRoomAsync(classRoomId);
        return result == null ? NotFound() : Ok(result);
    }

    // ================= CREATE =================
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] StudentDto dto)
    {
        var result =
            await _service.CreateAsync(dto);

        dto.PhotoUrl =
            await SavePhoto(dto.Photo, result.AdmissionNo);

        return Ok(result);
    }

    // ================= GET ALL =================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    // ================= UPDATE =================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromForm] StudentDto dto)
    {
        var existing =
            await _service.GetByIdAsync(id);

        if (existing == null)
            return NotFound();

        // delete old photo if new uploaded
        if (dto.Photo != null &&
            !string.IsNullOrWhiteSpace(existing.PhotoUrl))
        {
            DeletePhoto(existing.PhotoUrl);
        }

        dto.PhotoUrl =
            dto.Photo != null
                ? await SavePhoto(dto.Photo, dto.AdmissionNo)
                : existing.PhotoUrl;

        var result =
            await _service.UpdateAsync(id, dto);

        return Ok(result);
    }

    // ================= DELETE =================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing =
            await _service.GetByIdAsync(id);

        if (existing == null)
            return NotFound();

        if (!string.IsNullOrWhiteSpace(existing.PhotoUrl))
        {
            DeletePhoto(existing.PhotoUrl);
        }

        await _service.DeleteAsync(id);

        return Ok();
    }

    // ================= PRIVATE FILE HANDLER =================
    // ================= SAVE PHOTO =================
    private async Task<string?> SavePhoto(
        IFormFile? photo,
        string admissionNo)
    {
        if (photo == null)
            return null;

        var extension =
            Path.GetExtension(photo.FileName);

        var safeAdmissionNo =
            admissionNo.Replace("/", "_")
                       .Replace("\\", "_")
                       .Replace(" ", "_");

        var fileName =
            $"{safeAdmissionNo}{extension}";

        var uploadPath =
            Path.Combine(
                _env.WebRootPath ?? "wwwroot",
                "uploads"
            );

        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        var filePath =
            Path.Combine(uploadPath, fileName);

        using var stream =
            new FileStream(filePath, FileMode.Create);

        await photo.CopyToAsync(stream);

        return $"/uploads/{fileName}";
    }

    // ================= DELETE PHOTO =================
    private void DeletePhoto(string? photoUrl)
    {
        if (string.IsNullOrWhiteSpace(photoUrl))
            return;

        var fileName =
            Path.GetFileName(photoUrl);

        var filePath =
            Path.Combine(
                _env.WebRootPath ?? "wwwroot",
                "uploads",
                fileName
            );

        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }
    }
}