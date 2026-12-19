using ClinicManagementSystem.Repositories;
using ClinicManagmentSystem.Entities;

namespace ClinicManagmentSystem.Repo.InterFace
{
    public interface IDoctorRepository : IGenericRepository<Doctor , int>
    {

        Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default);
        Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default);

    }
}
