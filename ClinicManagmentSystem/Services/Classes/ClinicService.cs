using AutoMapper;
using ClinicManagementSystem.Repositories;
using ClinicManagmentSystem.DTOs;
using ClinicManagmentSystem.Entities;
using ClinicManagmentSystem.Services.InterFace;

namespace ClinicManagmentSystem.Services.Classes
{
    public class ClinicService(IGenericRepository<
        Clinic , int> clinicRepository,
        IMapper mapper
        ) : IClinicService
    {

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await clinicRepository.GetAllAsync(ct);
            if (clinics == null) return null;
            return mapper.Map<IEnumerable<ClinicDto>>(clinics);

        }

        public async Task<ClinicDto?> GetByIDlAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic == null) return null;
            return mapper.Map<ClinicDto>(clinic);
        }

        public async Task<ClinicDto> CreateClinicAsync(CreateClinicDto createClinicDto, CancellationToken ct = default)
        {
           var clinic = mapper.Map<Clinic>(createClinicDto);
           await clinicRepository.AddAsync(clinic, ct);
            return mapper.Map<ClinicDto>(clinic);
        }
        public async Task<bool> UpdateAsync(int id, UpdateClinicDto updateClinicDto, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            mapper.Map(updateClinicDto, clinic);
            return await clinicRepository.UpdateAsync(clinic) > 0;
        }


        public async Task<bool> ChangeStatusAsync(int id, ChangeStatusDto changeStatusDto, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            clinic.IsActive = changeStatusDto.IsActive;
            return await clinicRepository.UpdateAsync(clinic) > 0;
        }

        
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            //mapper.Map(updateClinicDto, clinic);
            return await clinicRepository.DeleteAsync(clinic) > 0;
        }

      

       

    
    }
}
