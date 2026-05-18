using SMS.Domain.Entities;

public class AppSetting
{
    public Guid Id { get; set; }

    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;

    public string? Description { get; set; }

    // ✅ NEW
    public Guid? AcademicSessionId { get; set; }
    public AcademicSession? AcademicSession { get; set; }

    public bool IsActive { get; set; } = true;
}