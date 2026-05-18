using AutoMapper;
using SMS.Application.DTOs;
using SMS.Domain.Entities;

namespace SMS.Application.Mapping
{
    public class AcademicSessionMapping : Profile
    {
        public AcademicSessionMapping()
        {
            // ================= ENTITY -> DTO =================
            CreateMap<AcademicSession, AcademicSessionDto>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.Id))

                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.Name))

                .ForMember(dest => dest.StartDate,
                    opt => opt.MapFrom(src => src.StartDate))

                .ForMember(dest => dest.EndDate,
                    opt => opt.MapFrom(src => src.EndDate))

                .ForMember(dest => dest.IsActive,
                    opt => opt.MapFrom(src => src.IsActive));

            // ================= DTO -> ENTITY =================
            CreateMap<AcademicSessionDto, AcademicSession>()
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore()); // generated in service
        }
    }
}