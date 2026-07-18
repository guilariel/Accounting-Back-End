using Accounting.Infraestructure.Repositories;
using AccountingDLL;
using AccountingDLL.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Accounting.Infraestructure.EF
{
    public class AccountingUnitOfWork
    {
        private AccountingDbContext _context { get; }
        public UserRolesRepository UserRolesRepository { get; }
        public CompanyRepository CompanyRepository { get; }
        public BranchRepository BranchRepository { get; }
        public AccountRepository AccountRepository { get; }
        public JournalEntriesRepository JournalEntriesRepository { get; }
        public JournalEntryLinesRepository JournalEntryLinesRepository { get; }
        public UserBranchRepository UserBranchRepository { get; }
        public BalanceRepository BalanceRepository { get; }
        public BalanceSnapshotRepository BalanceSnapshotRepository { get; }
        public LedgerRepository LedgerRepository { get; }

        public AccountingUnitOfWork(AccountingDbContext accountingDbContext)
        {
            _context = accountingDbContext;
            UserRolesRepository = new UserRolesRepository(_context);
            CompanyRepository = new CompanyRepository(_context);
            BranchRepository = new BranchRepository(_context);
            AccountRepository = new AccountRepository(_context);
            JournalEntriesRepository = new JournalEntriesRepository(_context);
            JournalEntryLinesRepository = new JournalEntryLinesRepository(_context);
            UserBranchRepository = new UserBranchRepository(_context);
            BalanceRepository = new BalanceRepository(_context);
            BalanceSnapshotRepository = new BalanceSnapshotRepository(_context);
            LedgerRepository = new LedgerRepository(_context);
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public async Task<IDbContextTransaction> BeginTransactionAsync(
            CancellationToken cancellationToken)
        {
            return await _context.Database.BeginTransactionAsync(cancellationToken);
        }
    }
}
