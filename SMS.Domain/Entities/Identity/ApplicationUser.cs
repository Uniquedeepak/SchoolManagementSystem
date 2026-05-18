

using Microsoft.AspNetCore.Identity;

namespace SMS.Domain.Entities.Identity
{
    public class ApplicationUser : IdentityUser
    {
        // 👤 Basic Profile
        public string FullName { get; set; }
        public string? Address { get; set; }

        // 🏫 School-specific fields
        public string? EmployeeCode { get; set; }   // for staff users
        public string? StudentAdmissionNo { get; set; } // optional mapping if parent login later

        // 📅 Tracking
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
