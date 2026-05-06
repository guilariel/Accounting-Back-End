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
    public interface IJournalEntryLinesRepository
    {
        
    }
    public class JournalEntryLinesRepository : EFRepository<JournalEntryLine>, IJournalEntryLinesRepository
    {
        public JournalEntryLinesRepository(DbContext context) : base(context)
        {
        }
        public async Task<List<JournalEntryLine>> GetAllByAccountId(int accountId)
        {
            return await _context.Set<JournalEntryLine>().Where(j => j.account_id == accountId).ToListAsync();
        }
    }
}