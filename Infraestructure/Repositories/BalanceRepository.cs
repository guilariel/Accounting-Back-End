using Accounting.Domain;
using Accounting.Infraestructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infraestructure.Repositories
{
    public interface IBalanceRepository
    {
        public Task<ActualBalance?> GetByAccountIdAsync(int accountId);
    }
    public class BalanceRepository : EFRepository<ActualBalance>, IBalanceRepository
    {
        public BalanceRepository(DbContext context) : base(context)
        {
        }
        public async Task<ActualBalance?> GetByAccountIdAsync(int accountId)
        {
            return await _context.Set<ActualBalance>().FirstOrDefaultAsync(b => b.account_id == accountId);
        }
    }
}