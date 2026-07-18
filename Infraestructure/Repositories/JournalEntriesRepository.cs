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
    public interface IJournalEntriesRepository : IRepository<JournalEntry>
    {
        Task<List<int>> GetIdsByCompanyIdAsync(int BranchId, CancellationToken cancellationToken);
        Task<List<JournalEntry>> GetJournalEntriesByIds(List<int> Ids, CancellationToken cancellationToken);
    }
    public class JournalEntriesRepository : EFRepository<JournalEntry>, IJournalEntriesRepository
    {
        public JournalEntriesRepository(DbContext context) : base(context)
        {
        }
        public async Task<List<int>> GetIdsByCompanyIdAsync(int BranchId, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().Where(e => e.branch_id == BranchId).Select(e => e.id).ToListAsync(cancellationToken);
        }
        public async Task<List<JournalEntry>> GetJournalEntriesByIds(List<int> Ids, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().Where(e => Ids.Contains(e.id)).ToListAsync(cancellationToken);
        }
    }
}
