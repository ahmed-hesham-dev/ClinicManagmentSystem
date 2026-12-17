namespace ClinicManagementSystem.Repositories;

public interface IGenericRepository<TEntity, TKey> where TEntity : class
{
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
    Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default);
    Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
    Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default);
    Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
}