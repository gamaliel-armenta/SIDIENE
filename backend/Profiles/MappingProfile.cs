using AutoMapper;
using SidieneApi.DTOs;
using SidieneApi.Models;

namespace SidieneApi.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Student, StudentResponseDto>();
            CreateMap<StudentCreateDto, Student>();
            CreateMap<StudentUpdateDto, Student>();

            // Staff mappings
            CreateMap<Staff, StaffResponseDto>();
            CreateMap<StaffCreateDto, Staff>();
            CreateMap<StaffUpdateDto, Staff>();

            // Incident mappings
            CreateMap<Incidencia, IncidentResponseDto>();
            CreateMap<IncidentCreateDto, Incidencia>();
            CreateMap<IncidentUpdateDto, Incidencia>();

            CreateMap<TutorCreateDto, Tutor>()
                .ForMember(dest => dest.Estudiantes, opt => opt.Ignore()) // Se manejan aparte
                .ForMember(dest => dest.Parentesco, opt => opt.Ignore());

            CreateMap<TutorUpdateDto, Tutor>()
                .ForMember(dest => dest.Estudiantes, opt => opt.Ignore())
                .ForMember(dest => dest.Parentesco, opt => opt.Ignore());

            CreateMap<Tutor, TutorResponseDto>()
                .ForMember(dest => dest.Parentesco, opt => opt.MapFrom(src => src.Parentesco != null ? src.Parentesco.Tipo : null));


            CreateMap<Expediente, ExpedienteResponseDto>();
            CreateMap<Student, StudentInfoDto>();
            CreateMap<Incidencia, IncidenciaInfoDto>();
            CreateMap<Acuerdo, AcuerdoInfoDto>();
        }
    }
}