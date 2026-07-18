using Accounting.Application.Dtos;
using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infraestructure.Repositories
{
    public interface IBranchRepository : IRepository<Branch>
    {
        Task<Branch?> GetByNameAsync(string name, CancellationToken cancellationToken);
        Task<List<Branch>> GetAllByCompanyIdAsync(int companyId, CancellationToken cancellationToken);
        Task<List<Branch>> GetAllByIds(List<int> branchIds, CancellationToken cancellationToken);
        Task<List<Branch>> GetAllByNames(List<string> branchNames, CancellationToken cancellationToken);
        Task<List<int>> GetBranchesIds(List<BranchDto> branches, CancellationToken cancellationToken);

    }
    public class BranchRepository : EFRepository<Branch>, IBranchRepository
    {
        public BranchRepository(DbContext context) : base(context)
        {
        }

        public async Task<Branch?> GetByNameAsync(string name, CancellationToken cancellationToken)
        {
            return await _entities.FirstOrDefaultAsync(b => b.name == name, cancellationToken);
        }
        public async Task<List<Branch>> GetAllByCompanyIdAsync(int companyId, CancellationToken cancellationToken)
        {
            return await _entities.Where(b => b.company_id == companyId).ToListAsync(cancellationToken);
        }
        public async Task<List<Branch>> GetAllByIds(List<int> branchIds, CancellationToken cancellationToken)
        {
            return await _entities.Where(b => branchIds.Contains(b.id)).ToListAsync(cancellationToken);
        }
        public async Task<List<Branch>> GetAllByNames(List<string> branchNames, CancellationToken cancellationToken)
        {
            return await _entities.Where(n => branchNames.Contains(n.name)).ToListAsync(cancellationToken);
        }
        public async Task<List<int>> GetBranchesIds(List<string> names, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().Where(n => names.Contains(n.name)).Select(i => i.id).ToListAsync(cancellationToken);
        }
        public async Task<List<int>> GetBranchesIds(List<BranchDto> branches, CancellationToken cancellationToken)
        {
            var names = branches.Select(b => b.name).ToList();
            return await _entities.AsNoTracking().Where(n => names.Contains(n.name)).Select(i => i.id).ToListAsync(cancellationToken);
        }
    }
}