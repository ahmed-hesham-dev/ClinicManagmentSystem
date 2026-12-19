using ClinicManagmentSystem.DTOs;
using ClinicManagmentSystem.DTOs.DoctorDtos;

namespace ClinicManagmentSystem.Services.InterFace
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default);
        Task<DoctorDto?> GetByIDAsync(int id , CancellationToken ct = default);
        Task<DoctorDto?> CreateAsync(CreateDoctorDto createDoctorDto, CancellationToken ct = default);
        Task<bool?> UpdateAsync(int id , UpdateDoctorDto Dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id ,  CancellationToken ct = default);


    }
}
