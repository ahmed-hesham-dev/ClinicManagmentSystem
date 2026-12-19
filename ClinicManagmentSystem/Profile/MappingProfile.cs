using AutoMapper;

using ClinicManagmentSystem.DTOs;
using ClinicManagmentSystem.DTOs.DoctorDtos;
using ClinicManagmentSystem.Entities;

namespace ClinicManagementSystem.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Clinic, ClinicDto>();
        CreateMap<CreateClinicDto, Clinic>();
        CreateMap<UpdateClinicDto, Clinic>();

        CreateMap<Doctor, DoctorDto>();
        CreateMap<CreateDoctorDto, Doctor>();
        CreateMap<UpdateDoctorDto, Doctor>();
    }
}