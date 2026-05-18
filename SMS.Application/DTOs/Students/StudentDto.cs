using Microsoft.AspNetCore.Http;
using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Student
{
    public class StudentDto
    {
        // ================= BASIC =================

        public Guid Id { get; set; }

        public string AdmissionNo { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string? LastName { get; set; }

        public string FullName { get; set; } = string.Empty;

        // ================= CBSE =================

        public string? CBSERegistrationNo { get; set; }

        public string? RollNo { get; set; }

        public string? APAARId { get; set; }

        public string? AadhaarNo { get; set; }

        public string? PAN { get; set; }

        // ================= PERSONAL =================

        public DateTime? DOB { get; set; }

        public Gender Gender { get; set; }

        public BloodGroup? BloodGroup { get; set; }

        public string? Nationality { get; set; }

        public string? MotherTongue { get; set; }

        public string? PhotoUrl { get; set; }

        public IFormFile? Photo { get; set; }

        // ================= CATEGORY =================

        public Guid? StudentCategoryId { get; set; }

        public string? StudentCategoryName { get; set; }

        public string? Religion { get; set; }

        public string? Caste { get; set; }

        // ================= FAMILY =================

        public string? FatherName { get; set; }

        public string? FatherMobile { get; set; }

        public string? MotherName { get; set; }

        public string? MotherMobile { get; set; }

        public string? EmergencyContactNo { get; set; }

        // ================= ADDRESS =================

        public string? AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        public string? City { get; set; }

        public string? District { get; set; }

        public string? State { get; set; }

        public string? Pincode { get; set; }

        // ================= ACADEMIC =================

        public Guid ClassRoomId { get; set; }

        public string ClassName { get; set; } = string.Empty;

        public string SectionName { get; set; } = string.Empty;

        public string? StreamName { get; set; }

        public Guid AcademicSessionId { get; set; }

        public string AcademicSessionName { get; set; } = string.Empty;

        public DateTime? AdmissionDate { get; set; }

        public string? PreviousSchool { get; set; }

        public string? TCNumber { get; set; }

        public DateTime? TCDate { get; set; }

        // ================= STATUS =================

        public StudentStatus Status { get; set; }

        public bool IsActive { get; set; }

        // ================= TRANSPORT =================

        public Guid? StudentTransportId { get; set; }

        public Guid? TransportRouteId { get; set; }

        public string? TransportRouteName { get; set; }

        public decimal? MonthlyTransportFee { get; set; }

        public bool HasTransport { get; set; }

        // ================= FEES SUMMARY =================

        public decimal TotalDemand { get; set; }

        public decimal TotalPaid { get; set; }

        public decimal TotalDue { get; set; }
    }
}