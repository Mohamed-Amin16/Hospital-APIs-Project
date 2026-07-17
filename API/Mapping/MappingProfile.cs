using Application.DTOs;
using Application.DTOs.Clinic;
using Application.DTOs.Doctor;
using Application.DTOs.DoctorSchedule;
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
                     .ForMember(dest => dest.NationalId, opt => opt.MapFrom(src => src.User.NationalId))
                     .ForMember(dest => dest.Picture, opt => opt.MapFrom(src => src.User.Picture))
                     .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic.Name));
            
            CreateMap<UpdateDoctorDto, Doctor>()
                .ForMember(dest => dest.User, opt => opt.Ignore());


            CreateMap<CreateDoctorScheduleDto, DoctorSchedule>();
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
        }
    }
}