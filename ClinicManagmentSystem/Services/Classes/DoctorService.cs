using AutoMapper;
using ClinicManagmentSystem.DTOs;
using ClinicManagmentSystem.DTOs.DoctorDtos;
using ClinicManagmentSystem.Entities;
using ClinicManagmentSystem.Repo.InterFace;
using ClinicManagmentSystem.Services.InterFace;

namespace ClinicManagmentSystem.Services.Classes
{
    public class DoctorService(
        IDoctorRepository doctorRepository,
        IMapper mapper
        ) : IDoctorService
    {
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await doctorRepository.GetAllWithClinicAsync(ct);
            return mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }
        public async Task<DoctorDto?> GetByIDAsync(int id, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdAsync(id,ct);
            if (doctor is null) return null;
            return mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto?> CreateAsync( CreateDoctorDto Dto, CancellationToken ct = default)
        {
            var doctor = mapper.Map<Doctor>(Dto);
            if (await doctorRepository.AddAsync(doctor, ct) == 0) return null;
            return await GetByIDAsync(doctor.id, ct);

        }
        public async Task<bool?> UpdateAsync(int id, UpdateDoctorDto Dto, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return null;
            mapper.Map(Dto, doctor);
            return await doctorRepository.UpdateAsync(doctor, ct) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;
            return await doctorRepository.DeleteAsync(doctor, ct) > 0;
        }

      
     

       
    }
}
