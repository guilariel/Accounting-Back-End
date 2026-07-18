using Accounting;
using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccountingDLL
{
    public interface ICompanyRepository : IRepository<Company>
    {
        Task<List<Company>> GetCompaniesByIdAsync(List<int> companiesId, CancellationToken cancellationToken);
        Task<List<Company>> GetCompaniesByIdAsync(int companyId, CancellationToken cancellationToken);
        Task<Company?> GetByNameAsync(string name, CancellationToken cancellationToken);
        Task<List<Company>> GetByCompanyIdsOfBranches(List<Branch> branches, CancellationToken cancellationToken);
    }
    public class CompanyRepository : EFRepository<Company>, ICompanyRepository
    {
        public CompanyRepository(DbContext context) : base(context)
        {
        }
        public async Task<List<Company>> GetCompaniesByIdAsync(List<int> companiesId, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().Where(c => companiesId.Contains(c.id)).ToListAsync(cancellationToken);
        }
        public async Task<List<Company>> GetCompaniesByIdAsync(int companyId, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().Where(c => c.id == companyId).ToListAsync(cancellationToken);
        }
        public async Task<Company?> GetByNameAsync(string name, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().FirstOrDefaultAsync(c => c.name == name);
        }
        public async Task<List<Company>> GetByCompanyIdsOfBranches(List<Branch> branches, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().Where(c => branches.Select(b => b.company_id).Contains(c.id)).ToListAsync(cancellationToken);
        }
    }
}