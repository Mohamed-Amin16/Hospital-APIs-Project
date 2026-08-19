using Application.DTOs;
using Application.DTOs.Clinic;
using Application.DTOs.Doctor;
using Application.DTOs.DoctorSchedule;
using Application.DTOs.Employee;
using Application.DTOs.Patient;
using AutoMapper;
using Domain.Entities;

namespace API.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Clinic, ClinicDto>().ReverseMap();

            CreateMap<CreateClinicDto, Clinic>()
                .ForMember(dest => dest.Picture, opt => opt.Ignore());

            CreateMap<UpdateClinicDto, Clinic>()
                 .ForMember(dest => dest.Picture, opt => opt.Ignore());

            CreateMap<Doctor, DoctorDto>()
                     .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
                     .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.User.PhoneNumber))
                     .ForMember(dest => dest.Picture, opt => opt.MapFrom(src => src.User.Picture))
                     .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic.Name));

            CreateMap<UpdateDoctorDto, Doctor>()
                .ForMember(dest => dest.User, opt => opt.Ignore());

            CreateMap<CreateDoctorScheduleDto, DoctorSchedule>()
    .ForMember(dest => dest.StartTime, opt => opt.Ignore())
    .ForMember(dest => dest.EndTime, opt => opt.Ignore());
            CreateMap<DoctorSchedule, DoctorScheduleDto>()
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.Name));

            CreateMap<UpdateDoctorScheduleDto, DoctorSchedule>()
                .ForMember(dest => dest.Doctor, opt => opt.Ignore());

            CreateMap<Patient, PatientDto>()
               .IncludeMembers(src => src.User);

            CreateMap<UpdatePatientDto, Patient>()
               .ForMember(dest => dest.User, opt => opt.Ignore());
            CreateMap<User, PatientDto>()
              .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Doctor, DoctorCardDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? (src.User != null ? src.User.FullName : string.Empty)))
                .ForMember(dest => dest.Picture, opt => opt.MapFrom(src => src.User != null ? src.User.Picture : null))
                .ForMember(dest => dest.ConsultationFee, opt => opt.MapFrom(src => src.ConsultationFee ?? (src.Clinic != null ? src.Clinic.DefaultPrice : 100)));

            CreateMap<Clinic, ClinicNameDto>();

            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.User != null ? src.User.PhoneNumber : null))
                .ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => src.User != null ? src.User.BirthDate : null))
                .ForMember(dest => dest.Picture, opt => opt.MapFrom(src => src.User != null ? src.User.Picture : null));

            CreateMap<UpdateEmployeeDto, Employee>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}