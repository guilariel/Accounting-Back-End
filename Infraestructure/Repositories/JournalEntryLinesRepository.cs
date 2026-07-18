using Accounting;
using Accounting.Application.Dtos;
using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccountingDLL.Repositories
{
    public interface IJournalEntryLinesRepository : IRepository<JournalEntryLine>
    {
        Task<List<JournalEntryLine>> GetAllByAccountId(int accountId, CancellationToken cancellationToken);
        Task<List<JournalEntryLine>> GetEntryLinesByAccount(int accountId, int branchId, CancellationToken cancellationToken);
    }
    public class JournalEntryLinesRepository : EFRepository<JournalEntryLine>, IJournalEntryLinesRepository
    {
        public JournalEntryLinesRepository(DbContext context) : base(context)
        {
        }
        public async Task<List<JournalEntryLine>> GetAllByAccountId(int accountId, CancellationToken cancellationToken)
        {
            return await _entities.Where(j => j.account_id == accountId).ToListAsync(cancellationToken);
        }
        public async Task<List<JournalEntryLine>> GetEntryLinesByAccount(int accountId, int branchId, CancellationToken cancellationToken)
        {
            return await _entities.Where(j => j.account_id == accountId && j.JournalEntry.branch_id == branchId).Include(u => u.JournalEntry).Include(u => u.Account).ToListAsync(cancellationToken);
        }
    }
}
