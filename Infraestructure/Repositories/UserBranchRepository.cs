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
    public interface IUserBranchRepository
    {
        Task<List<int>> GetBranchesIdsByUserIdAsync(string userId);
    }
    public class UserBranchRepository : EFRepository<UserBranch>, IUserBranchRepository
    {
        public UserBranchRepository(DbContext context) : base(context)
        {
        }
        public async Task<List<int>> GetBranchesIdsByUserIdAsync(string userId)
        {
            return await _entities.AsNoTracking().Where(i => i.user_id == userId).Select(i => i.branch_id).ToListAsync();
        }
        public async Task<List<int>> GetRoleIdByUserIdAndBranchId(string userId, List<int> branchId)
        {
            return await _entities.AsNoTracking().Where(i => i.user_id == userId && branchId.Contains(i.branch_id)).Select(i => i.role_id).ToListAsync();
        }
        public async Task<List<int>> GetBranchsByUserIdAsync(string userId)
        {
            return await _entities.AsNoTracking().Where(i => i.user_id == userId).Select(i => i.branch_id).ToListAsync();
        }
    }
}