using AutoMapper;
using SMS.Application.DTOs;
using SMS.Domain.Entities;

namespace SMS.Application.Mapping
{
    public class ClassMapping : Profile
    {
        public ClassMapping()
        {
            // =====================================================
            // ENTITY -> DTO
            // =====================================================

            CreateMap<ClassRoom, ClassDto>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.Id))

                .ForMember(dest => dest.ClassMasterId,
                    opt => opt.MapFrom(src => src.ClassMasterId))

                .ForMember(dest => dest.ClassName,
                    opt => opt.MapFrom(src =>
                        src.ClassMaster != null ? src.ClassMaster.Name : string.Empty))

                .ForMember(dest => dest.DisplayOrder,
                    opt => opt.MapFrom(src =>
                        src.ClassMaster != null ? src.ClassMaster.DisplayOrder : 0))

                // ================= SECTION =================

                .ForMember(dest => dest.SectionId,
                    opt => opt.MapFrom(src => src.SectionId))

                .ForMember(dest => dest.SectionName,
                    opt => opt.MapFrom(src =>
                        src.Section != null ? src.Section.Name : string.Empty))

                // ================= STREAM =================

                .ForMember(dest => dest.StreamId,
                    opt => opt.MapFrom(src => src.StreamId))

                .ForMember(dest => dest.StreamName,
                    opt => opt.MapFrom(src =>
                        src.Stream != null ? src.Stream.Name : null))

                // ================= SESSION =================

                .ForMember(dest => dest.AcademicSessionId,
                    opt => opt.MapFrom(src => src.AcademicSessionId))

                .ForMember(dest => dest.AcademicSessionName,
                    opt => opt.MapFrom(src =>
                        src.AcademicSession != null
                            ? src.AcademicSession.Name
                            : string.Empty))

                // ================= META =================

                .ForMember(dest => dest.DisplayName,
                    opt => opt.MapFrom(src => src.DisplayName));

            // =====================================================
            // DTO -> ENTITY
            // =====================================================

            CreateMap<ClassDto, ClassRoom>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ClassMaster, opt => opt.Ignore())
                .ForMember(dest => dest.Section, opt => opt.Ignore())
                .ForMember(dest => dest.Stream, opt => opt.Ignore())
                .ForMember(dest => dest.AcademicSession, opt => opt.Ignore());
        }
    }
}