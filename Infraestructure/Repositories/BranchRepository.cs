using Accounting.Domain;
using Accounting.Infraestructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infraestructure.Repositories
{
    public interface IBranchRepository
    {
    }
    public class BranchRepository : EFRepository<Branch>, IBranchRepository
    {
        public BranchRepository(DbContext context) : base(context)
        {
        }

        public async Task<Branch?> GetByNameAsync(string name)
        {
            return await _entities.FirstOrDefaultAsync(b => b.name == name);
        }
        public async Task<List<Branch>> GetAllByCompanyIdAsync(int companyId)
        {
            return await _entities.Where(b => b.company_id == companyId).ToListAsync();
        }
        public async Task<List<Branch>> GetAllByIds(List<int> branchIds)
        {
            return await _entities.Where(b => branchIds.Contains(b.id)).ToListAsync();
        }
    }
}