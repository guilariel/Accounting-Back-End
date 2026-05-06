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
    public interface ICompanyRepository
    {
        Task<List<Company>> GetCompaniesByIdAsync(List<int> companiesId);
    }
    public class CompanyRepository : EFRepository<Company>, ICompanyRepository
    {
        public CompanyRepository(DbContext context) : base(context)
        {
        }
        public async Task<List<Company>> GetCompaniesByIdAsync(List<int> companiesId)
        {
            return await _entities.AsNoTracking().Where(c => companiesId.Contains(c.id)).ToListAsync();
        }
        public async Task<List<Company>> GetCompaniesByIdAsync(int companyId)
        {
            return await _entities.AsNoTracking().Where(c => c.id == companyId).ToListAsync();
        }
        public async Task<Company?> GetByNameAsync(string name)
        {
            return await _entities.AsNoTracking().FirstOrDefaultAsync(c => c.name == name);
        }
        public async Task<List<Company>> GetByCompanyIdsOfBranches(List<Branch> branches)
        {
            return await _entities.AsNoTracking().Where(c => branches.Select(b => b.company_id).Contains(c.id)).ToListAsync();
        }
    }
}