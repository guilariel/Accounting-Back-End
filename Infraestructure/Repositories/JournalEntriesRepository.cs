using Accounting;
using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccountingDLL.Repositories
{
    public interface IJournalEntriesRepository
    {
        Task<List<int>> GetIdsByCompanyIdAsync(int BranchId);
        Task<List<JournalEntry>> GetJournalEntriesByIds(List<int> Ids);
    }
    public class JournalEntriesRepository : EFRepository<JournalEntry>, IJournalEntriesRepository
    {
        public JournalEntriesRepository(DbContext context) : base(context)
        {
        }
        public async Task<List<int>> GetIdsByCompanyIdAsync(int BranchId)
        {
            return await _entities.AsNoTracking().Where(e => e.branch_id == BranchId).Select(e => e.id).ToListAsync();
        }
        public async Task<List<JournalEntry>> GetJournalEntriesByIds(List<int> Ids)
        {
            return await _entities.AsNoTracking().Where(e => Ids.Contains(e.id)).ToListAsync();
        }
    }
}
