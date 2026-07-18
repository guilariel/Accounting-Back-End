using Microsoft.EntityFrameworkCore;

namespace Accounting.Infraestructure.EF
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken);
        Task<T?> GetByIdAsync<TKey>(
    TKey key,
    CancellationToken cancellationToken);
        Task AddAsync(T entity, CancellationToken cancellationToken);
        Task UpdateAsync(T entity, CancellationToken cancellationToken);
        Task DeleteAsync(T entity, CancellationToken cancellationToken);
    }
    public class EFRepository<T> : IRepository<T> where T : class
    {
        protected readonly DbContext _context;
        protected readonly DbSet<T> _entities;
        public EFRepository(DbContext context)
        {
            _context = context;
            _entities = _context.Set<T>();
        }
        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken) => 
            await _entities.ToListAsync(cancellationToken);
        public async Task<T?> GetByIdAsync<TKey>(
    TKey key,
    CancellationToken cancellationToken)
        {
            return await _entities.FindAsync(new object[] { key! }, cancellationToken);
        }
        public virtual async Task AddAsync(T entity, CancellationToken cancellationToken)
        {
            await _entities.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateAsync(T entity, CancellationToken cancellationToken)
        {
            _entities.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
        public virtual async Task DeleteAsync(T entity, CancellationToken cancellationToken)
        {
            _entities.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
