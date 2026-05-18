using AutoMapper;
using SMS.Application.DTOs.Fee;
using SMS.Domain.Entities;

namespace SMS.Application.Mapping
{
    public class FeeMappingProfile : Profile
    {
        public FeeMappingProfile()
        {
            // =====================================================
            // FEE STRUCTURE
            // =====================================================

            CreateMap<FeeStructure, FeeStructureDto>()
                .ForMember(d => d.ClassRoomId,
                    opt => opt.MapFrom(s => s.ClassRoomId))

                .ForMember(d => d.ClassName,
                    opt => opt.MapFrom(s =>
                        s.ClassRoom != null &&
                        s.ClassRoom.ClassMaster != null
                            ? s.ClassRoom.ClassMaster.Name
                            : string.Empty))

                .ForMember(d => d.SectionName,
                    opt => opt.MapFrom(s =>
                        s.ClassRoom != null &&
                        s.ClassRoom.Section != null
                            ? s.ClassRoom.Section.Name
                            : string.Empty))

                .ForMember(d => d.StreamName,
                    opt => opt.MapFrom(s =>
                        s.ClassRoom != null &&
                        s.ClassRoom.Stream != null
                            ? s.ClassRoom.Stream.Name
                            : null))

                .ForMember(d => d.AcademicSessionName,
                    opt => opt.MapFrom(s =>
                        s.ClassRoom != null &&
                        s.ClassRoom.AcademicSession != null
                            ? s.ClassRoom.AcademicSession.Name
                            : string.Empty))

                .ForMember(d => d.FeeTypeName,
                    opt => opt.MapFrom(s =>
                        s.FeeType != null ? s.FeeType.Name : string.Empty))

                .ForMember(d => d.Rules,
                    opt => opt.MapFrom(s => s.Rules));

            CreateMap<FeeDemand, FeeDemandDto>()
                .ForMember(
                    dest => dest.StudentName,
                    opt => opt.MapFrom(src =>
                        src.Student != null
                            ? src.Student.FullName
                            : string.Empty
                    )
                )
                .ForMember(
                    dest => dest.StudentClass,
                    opt => opt.MapFrom(src =>
                        src.Student != null &&
                        src.Student.ClassRoom != null
                            ? src.Student.ClassRoom.DisplayName
                            : string.Empty
                    )
                );

            CreateMap<FeeDemandDetail, FeeDemandDetailDto>();

            // =====================================================
            // DTO -> ENTITY
            // =====================================================

            CreateMap<FeeStructureDto, FeeStructure>()
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.ClassRoom, opt => opt.Ignore())
                .ForMember(d => d.FeeType, opt => opt.Ignore())
                .ForMember(d => d.Rules, opt => opt.MapFrom(s => s.Rules));

            CreateMap<FeeDemandDto, FeeDemand>();
            CreateMap<FeeDemandDetailDto, FeeDemandDetail>();
        }
    }
}