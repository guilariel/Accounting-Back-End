using Accounting;
using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AccountingDLL.Repositories
{
    public interface IUserBranchRepository : IRepository<UserBranch>
    {
        Task<List<int>> GetBranchesIdsByUserIdAsync(string userId, CancellationToken cancellationToken);
        Task<List<int>> GetRoleIdByUserIdAndBranchId(string userId, List<int> branchId, CancellationToken cancellationToken);
        Task<List<int>> GetBranchsByUserIdAsync(string userId, CancellationToken cancellationToken);
    }
    public class UserBranchRepository : EFRepository<UserBranch>, IUserBranchRepository
    {
        public UserBranchRepository(DbContext context) : base(context)
        {
        }
        public async Task<List<int>> GetBranchesIdsByUserIdAsync(string userId, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().Where(i => i.user_id == userId).Select(i => i.branch_id).ToListAsync(cancellationToken);
        }
        public async Task<List<int>> GetRoleIdByUserIdAndBranchId(string userId, List<int> branchId, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().Where(i => i.user_id == userId && branchId.Contains(i.branch_id)).Select(i => i.role_id).ToListAsync(cancellationToken);
        }
        public async Task<List<int>> GetBranchsByUserIdAsync(string userId, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().Where(i => i.user_id == userId).Select(i => i.branch_id).ToListAsync(cancellationToken);
        }
    }
}