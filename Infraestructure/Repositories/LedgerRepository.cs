using Accounting.Domain;
using Accounting.Infraestructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infraestructure.Repositories
{

    public interface ILedgerRepository
    {
    }
    public class LedgerRepository : EFRepository<LedgerEntry>, ILedgerRepository
    {
        public LedgerRepository(DbContext context) : base(context)
        {
        }
        public async Task<LedgerEntry?> GetLatestByAccountId(int accountId)
        {
            return await _entities.Where(le => le.account_id == accountId)
                               .OrderByDescending(le => le.entry_date)
                               .FirstOrDefaultAsync();
        }
        public async Task<LedgerEntry?> GetByAccountIdAndDate(int accountId, DateTime date)
        {
            return await _entities.Where(le => le.account_id == accountId)
                               .OrderByDescending(le => le.entry_date <= date)
                               .FirstOrDefaultAsync();
        }
    }
}
