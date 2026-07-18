using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infraestructure.Repositories
{
    public interface IBalanceSnapshotRepository : IRepository<BalanceSnapshot>
    {
        Task<BalanceSnapshot?> GetBalanceSnapshotBranchAsync(int branch_id, CancellationToken cancellationToken);
        Task<BalanceSnapshot?> GetBalanceSnapshotCompanyAsync(int company_id, CancellationToken cancellationToken);
        Task<List<BalanceSnapshot>> GetAllSnapshotsByBranchesAsync(List<int> ids, CancellationToken cancellationToken);
    }
    public class BalanceSnapshotRepository : EFRepository<BalanceSnapshot>, IBalanceSnapshotRepository
    {
        public BalanceSnapshotRepository(DbContext context) : base(context)
        {
        }
        public async Task<BalanceSnapshot?> GetBalanceSnapshotBranchAsync(int branch_id, CancellationToken cancellationToken)
        {
            return await _entities.Where(bs => bs.branch_id == branch_id).
                OrderByDescending(le => le.date).FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<BalanceSnapshot?> GetBalanceSnapshotCompanyAsync(int company_id, CancellationToken cancellationToken)
        {
            return await _entities.Where(bs => bs.CompanyId == company_id).
                OrderByDescending(le => le.date).FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<List<BalanceSnapshot>> GetAllSnapshotsByBranchesAsync(List<int> ids, CancellationToken cancellationToken )
        {
            return await _entities.Where(b => ids.Contains(b.branch_id)).ToListAsync(cancellationToken);
        }
    }
}