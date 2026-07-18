using Accounting.Domain;
using Accounting.Infraestructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infraestructure.Repositories
{

    public interface ILedgerRepository : IRepository<LedgerEntry>
    {
        Task<LedgerEntry?> GetLatestByAccountId(int accountId, CancellationToken cancellationToken);
        Task<LedgerEntry?> GetByAccountIdAndDate(int accountId, DateTime date, CancellationToken cancellationToken);
    }
    public class LedgerRepository : EFRepository<LedgerEntry>, ILedgerRepository
    {
        public LedgerRepository(DbContext context) : base(context)
        {
        }
        public async Task<LedgerEntry?> GetLatestByAccountId(int accountId, CancellationToken cancellationToken)
        {
            return await _entities.Where(le => le.account_id == accountId)
                               .OrderByDescending(le => le.entry_date)
                               .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<LedgerEntry?> GetByAccountIdAndDate(int accountId, DateTime date, CancellationToken cancellationToken)
        {
            return await _entities.Where(le => le.account_id == accountId)
                               .OrderByDescending(le => le.entry_date <= date)
                               .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
