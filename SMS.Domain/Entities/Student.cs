using SMS.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SMS.Domain.Entities
{
    [Index(nameof(AdmissionNo), IsUnique = true)]
    [Index(nameof(AadhaarNo), IsUnique = true)]
    [Index(nameof(APAARId), IsUnique = true)]
    public class Student : BaseEntity
    {
        public Guid Id { get; set; }

        // ================= BASIC =================

        [Required, MaxLength(20)]
        public string AdmissionNo { get; private set; } = string.Empty;

        [Required, MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}".Trim();

        // ================= CBSE IDENTIFIERS =================

        [MaxLength(30)]
        public string? CBSERegistrationNo { get; set; }

        [MaxLength(30)]
        public string? RollNo { get; set; }

        [MaxLength(30)]
        public string? APAARId { get; set; }

        [MaxLength(12)]
        public string? AadhaarNo { get; set; }

        [MaxLength(10)]
        public string? PAN { get; set; }

        // ================= PERSONAL =================

        public DateTime? DOB { get; set; }

        public Gender Gender { get; set; } = Gender.Unknown;

        public BloodGroup? BloodGroup { get; set; }

        public string? Nationality { get; set; }

        public string? MotherTongue { get; set; }

        public string? PhotoUrl { get; set; }

        // ================= CATEGORY =================

        public Guid? StudentCategoryId { get; set; }

        public StudentCategory? StudentCategory { get; set; }

        [MaxLength(50)]
        public string? Caste { get; set; }

        [MaxLength(50)]
        public string? Religion { get; set; }

        public bool Minority { get; set; } = false;

        public bool CWSN { get; set; } = false;

        public bool SingleGirlChild { get; set; } = false;

        public bool IsRTE { get; set; } = false;

        // =====================================================
        // CONTACT DETAILS
        // =====================================================

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? MobileNo { get; set; }

        [MaxLength(20)]
        public string? EmergencyContactNo { get; set; }

        // ================= PARENTS =================

        [MaxLength(100)]
        public string? FatherName { get; set; }

        [MaxLength(100)]
        public string? FatherQualification { get; set; }

        [MaxLength(100)]
        public string? FatherOccupation { get; set; }

        [MaxLength(10)]
        public string? FatherMobile { get; set; }

        [MaxLength(100)]
        public string? MotherName { get; set; }

        [MaxLength(100)]
        public string? MotherQualification { get; set; }

        [MaxLength(100)]
        public string? MotherOccupation { get; set; }

        [MaxLength(10)]
        public string? MotherMobile { get; set; }

        // ================= ADDRESS =================

        [MaxLength(200)]
        public string? AddressLine1 { get; set; }

        [MaxLength(200)]
        public string? AddressLine2 { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? District { get; set; }

        [MaxLength(100)]
        public string? State { get; set; }

        [MaxLength(6)]
        public string? Pincode { get; set; }

        // ================= ACADEMIC =================

        [Required]
        public Guid ClassRoomId { get; set; }

        public ClassRoom ClassRoom { get; set; } = null!;

        public DateTime AdmissionDate { get; set; }

        [MaxLength(200)]
        public string? PreviousSchool { get; set; }

        [MaxLength(50)]
        public string? TCNumber { get; set; }

        public DateTime? TCDate { get; set; }

        // ================= STATUS =================

        public StudentStatus Status { get; set; } = StudentStatus.Active;

        // ================= TRANSPORT =================

        public StudentTransport? StudentTransport { get; set; }

        // ================= FEES =================

        public ICollection<FeeDemand> FeeDemands { get; set; } = new List<FeeDemand>();

        public ICollection<FeeCollection> FeeCollections { get; set; } = new List<FeeCollection>();

        // ================= DOMAIN METHOD =================

        public void SetAdmissionNo(string admissionNo)
        {
            if (string.IsNullOrWhiteSpace(admissionNo))
                throw new ArgumentException("Invalid Admission Number");

            AdmissionNo = admissionNo;
        }
    }
}