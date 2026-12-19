using ClinicManagementSystem.Repositories;
using ClinicManagmentSystem.Context;
using ClinicManagmentSystem.Entities;
using ClinicManagmentSystem.Repo.InterFace;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagmentSystem.Repo.Classes
{
    public class DoctorRepository(ClinicDbContext context)
        : GenericRepository<Doctor, int>(context), IDoctorRepository
    {
        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
            => await context.Doctor.AsNoTracking().Include(C => C.Clinic).ToListAsync(ct);

        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
            => await context.Doctor.AsNoTracking().Include(d => d.Clinic).FirstOrDefaultAsync(d => d.id == id, ct);
    }
}
