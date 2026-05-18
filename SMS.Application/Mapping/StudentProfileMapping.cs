using AutoMapper;
using SMS.Application.DTOs.Student;
using SMS.Domain.Entities;

namespace SMS.Application.Mapping
{
    public class StudentProfileMapping : Profile
    {
        public StudentProfileMapping()
        {
            // =====================================================
            // ENTITY -> DTO
            // =====================================================

            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.FullName,
                    opt => opt.MapFrom(src =>
                        (src.FirstName + " " + src.LastName).Trim()))

                // ================= CLASS ROOM =================

                .ForMember(dest => dest.ClassRoomId,
                    opt => opt.MapFrom(src => src.ClassRoomId))

                .ForMember(dest => dest.ClassName,
                    opt => opt.MapFrom(src =>
                        src.ClassRoom != null && src.ClassRoom.ClassMaster != null
                            ? src.ClassRoom.ClassMaster.Name
                            : string.Empty))

                .ForMember(dest => dest.SectionName,
                    opt => opt.MapFrom(src =>
                        src.ClassRoom != null && src.ClassRoom.Section != null
                            ? src.ClassRoom.Section.Name
                            : string.Empty))

                .ForMember(dest => dest.StreamName,
                    opt => opt.MapFrom(src =>
                        src.ClassRoom != null && src.ClassRoom.Stream != null
                            ? src.ClassRoom.Stream.Name
                            : null))

                .ForMember(dest => dest.AcademicSessionId,
                    opt => opt.MapFrom(src =>
                        src.ClassRoom != null
                            ? src.ClassRoom.AcademicSessionId
                            : Guid.Empty))

                .ForMember(dest => dest.AcademicSessionName,
                    opt => opt.MapFrom(src =>
                        src.ClassRoom != null &&
                        src.ClassRoom.AcademicSession != null
                            ? src.ClassRoom.AcademicSession.Name
                            : string.Empty))

                // ================= CATEGORY =================

                .ForMember(dest => dest.StudentCategoryName,
                    opt => opt.MapFrom(src =>
                        src.StudentCategory != null
                            ? src.StudentCategory.Name
                            : null))

                // ================= TRANSPORT =================

                .ForMember(dest => dest.StudentTransportId,
                    opt => opt.MapFrom(src =>
                        src.StudentTransport != null
                            ? src.StudentTransport.Id
                            : (Guid?)null))

                 .ForMember(dest => dest.HasTransport,
                    opt => opt.MapFrom(src =>
                        src.StudentTransport != null
                            ? true
                            : false))

                .ForMember(dest => dest.TransportRouteId,
                    opt => opt.MapFrom(src =>
                        src.StudentTransport != null
                            ? src.StudentTransport.TransportRouteId
                            : (Guid?)null))

                .ForMember(dest => dest.TransportRouteName,
                    opt => opt.MapFrom(src =>
                        src.StudentTransport != null &&
                        src.StudentTransport.TransportRoute != null
                            ? src.StudentTransport.TransportRoute.RouteName
                            : null))

                .ForMember(dest => dest.MonthlyTransportFee,
                    opt => opt.MapFrom(src =>
                        src.StudentTransport != null
                            ? src.StudentTransport.TransportRoute.MonthlyCharge
                            : (decimal?)null))

                // ================= FEES =================

                .ForMember(dest => dest.TotalDemand,
                    opt => opt.MapFrom(src =>
                        src.FeeDemands.Sum(x => x.NetPayable)))

                .ForMember(dest => dest.TotalPaid,
                    opt => opt.MapFrom(src =>
                        src.FeeCollections.Sum(x => x.PaidAmount)))

                .ForMember(dest => dest.TotalDue,
                    opt => opt.MapFrom(src =>
                        src.FeeDemands.Sum(x => x.NetPayable)
                        - src.FeeCollections.Sum(x => x.PaidAmount)));

            // =====================================================
            // DTO -> ENTITY
            // =====================================================

            CreateMap<StudentDto, Student>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ClassRoom, opt => opt.Ignore())
                .ForMember(dest => dest.StudentCategory, opt => opt.Ignore())
                .ForMember(dest => dest.StudentTransport, opt => opt.Ignore())
                .ForMember(dest => dest.FeeDemands, opt => opt.Ignore())
                .ForMember(dest => dest.FeeCollections, opt => opt.Ignore());
        }
    }
}