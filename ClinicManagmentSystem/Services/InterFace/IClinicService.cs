using ClinicManagmentSystem.DTOs;

namespace ClinicManagmentSystem.Services.InterFace
{
    public interface IClinicService
    {
     Task<IEnumerable<ClinicDto>>GetAllAsync(CancellationToken ct = default);
     Task<ClinicDto?>GetByIDlAsync(int id , CancellationToken ct = default);

    Task<ClinicDto> CreateClinicAsync(CreateClinicDto createClinicDto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id ,UpdateClinicDto updateClinicDto, CancellationToken ct = default);


     Task<bool> DeleteAsync(int id, CancellationToken ct = default);

     Task <bool>  ChangeStatusAsync(int id, ChangeStatusDto changeStatusDto ,CancellationToken ct = default);
    }
}
