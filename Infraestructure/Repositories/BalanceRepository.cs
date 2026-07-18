using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infraestructure.Repositories
{
    public interface IBalanceRepository : IRepository<ActualBalance>
    {
        Task<ActualBalance?> GetByAccountIdAsync(int accountId, CancellationToken cancellationToken);
        Task<List<ActualBalance>> GetBalancesByAccountIds(List<int> ids, CancellationToken cancellationToken);
    }
    public class BalanceRepository : EFRepository<ActualBalance>, IBalanceRepository
    {
        public BalanceRepository(DbContext context) : base(context)
        {
        }
        public async Task<ActualBalance?> GetByAccountIdAsync(int accountId, CancellationToken cancellationToken)
        {
            return await _context.Set<ActualBalance>().FirstOrDefaultAsync(b => b.account_id == accountId, cancellationToken);
        }
        public async Task<List<ActualBalance>> GetBalancesByAccountIds(List<int> ids, CancellationToken cancellationToken)
        {
            return await _entities.Where(i => ids.Contains(i.account_id)).ToListAsync();
        }
    }
}