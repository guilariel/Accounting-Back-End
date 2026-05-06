using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using Microsoft.EntityFrameworkCore;
using Npgsql.TypeMapping;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccountingDLL.Repositories
{
    public interface IAccountRepository
    {
        Task<Account?> GetByNameAndBranchIdAsync(string name, int branchId);
        Task<List<Account>> GetAllByBranchAsync(int branchId);
    }
    public class AccountRepository : EFRepository<Account>, IAccountRepository
    {
        public AccountRepository(DbContext context) : base(context)
        {
        }
        public async Task<Account?> GetByNameAndBranchIdAsync(string name, int branchId)
        {
            return await _entities.AsNoTracking().FirstOrDefaultAsync(a => a.name == name && a.branch_id == branchId);
        }
        public async Task<List<Account>> GetAllByBranchAsync(int branchId)
        {
            return await _entities.AsNoTracking().Where(a => a.branch_id == branchId).ToListAsync();
        }
        public async Task<Account?> GetByNameAsync(string name)
        {
            return await _entities.AsNoTracking().FirstOrDefaultAsync(a => a.name == name);
        }
    }
}
