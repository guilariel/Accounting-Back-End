using Accounting.Application.Dtos;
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
    public interface IAccountRepository : IRepository<Account>
    {
        Task<Account?> GetByNameAndBranchIdAsync(string name, int branchId, CancellationToken cancellationToken);
        Task<List<Account>> GetAllByBranchAsync(int branchId, CancellationToken cancellationToken);
        Task<Account?> GetByNameAsync(string name, CancellationToken cancellationToken);
        Task<Account?> GetByParentIdAndBranchIdAsync(string parentAccountId, int branchId, CancellationToken cancellationToken);
        Task<List<Account>> GetAccountsByBranchesIds(List<int> branchesIds, CancellationToken cancellationToken);
    }
    public class AccountRepository : EFRepository<Account>, IAccountRepository
    {
        public AccountRepository(DbContext context) : base(context)
        {
        }
        public async Task<Account?> GetByNameAndBranchIdAsync(string name, int branchId, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().FirstOrDefaultAsync(a => a.name == name && a.branch_id == branchId, cancellationToken);
        }
        public async Task<List<Account>> GetAllByBranchAsync(int branchId, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().Where(a => a.branch_id == branchId).ToListAsync(cancellationToken);
        }
        public async Task<Account?> GetByNameAsync(string name, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().FirstOrDefaultAsync(a => a.name == name, cancellationToken);
        }
        public async Task<Account?> GetByParentIdAndBranchIdAsync(string parentAccountId, int branchId, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().FirstOrDefaultAsync(a => a.parent_account_id == parentAccountId && a.branch_id == branchId, cancellationToken);
        }
        public async Task<List<Account>> GetAllBalancesByBranchAsync(int branchId, CancellationToken cancellationToken)
        {
            return await _entities.Include(a => a.balance)
                .Where(a => a.branch_id == branchId)
                .ToListAsync(cancellationToken);
        }
        public async Task<List<Account>> GetAccountsByBranchesIds(List<int> branchesIds, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking()
                .Include(a => a.branch_id)
                .Include(a => a.parent_account_id)
                .Where(a => branchesIds.Contains(a.branch_id))
                .ToListAsync(cancellationToken);
        }
        public async Task<List<int>> GetIdsByAccountDtos(List<string> accountIds, List<int> branchIds, CancellationToken cancellationToken)
        {
            return await _entities.Where(n => accountIds.Contains(n.name) && branchIds.Contains(n.branch_id)).Select(i => i.id).ToListAsync(cancellationToken);
        }
    }
}