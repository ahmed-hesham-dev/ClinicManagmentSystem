using ClinicManagementSystem.Repositories;
using ClinicManagmentSystem.Context;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagmentSystem.Repo.Classes
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey>
        where TEntity : class
    {
        private readonly ClinicDbContext _dbcontext;
        private readonly DbSet<TEntity> _dbSet;

        public GenericRepository(ClinicDbContext context)
        {
            _dbcontext = context;
            _dbSet = context.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
            => await _dbSet.AsNoTracking().ToListAsync(ct);

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
            => await _dbSet.FindAsync(id, ct);

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            await _dbSet.AddAsync(entity, ct);
            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbSet.Update(entity);
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbSet.Remove(entity);
            return await SaveAsync(ct);
        }


        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}