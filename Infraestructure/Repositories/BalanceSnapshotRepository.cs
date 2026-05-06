using Accounting.Domain;
using Accounting.Infraestructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infraestructure.Repositories
{
    public interface IBalanceSnapshotRepository
    {
    }
    public class BalanceSnapshotRepository : EFRepository<BalanceSnapshot>, IBalanceSnapshotRepository
    {
        public BalanceSnapshotRepository(DbContext context) : base(context)
        {
        }
        public async Task<BalanceSnapshot?> GetBalanceSnapshotBranchAsync(int branch_id)
        {
            return await _entities.Where(bs => bs.branch_id == branch_id).
                OrderByDescending(le => le.date).FirstOrDefaultAsync();
        }
        public async Task<BalanceSnapshot?> GetBalanceSnapshotCompanyAsync(int company_id)
        {
            return await _entities.Where(bs => bs.CompanyId == company_id).
                OrderByDescending(le => le.date).FirstOrDefaultAsync();
        }
    }
}