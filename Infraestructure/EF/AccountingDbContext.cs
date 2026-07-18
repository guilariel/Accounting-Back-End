using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using AccountingDLL.DbEntities;
namespace Accounting.Infraestructure.EF
{
    public class AccountingDbContext : IdentityDbContext<IdentityUser>
    {
        public DbSet<Company> company { get; set; }
        public DbSet<Branch> branch { get; set; }
        public DbSet<Account> account { get; set; }
        public DbSet<UserRole> user_roles { get; set; }
        public DbSet<JournalEntryLine> journal_entry_lines { get; set; }
        public DbSet<JournalEntry> journal_entries { get; set; }
        public DbSet<UserBranch> user_branch { get; set; }
        public DbSet<ActualBalance> balance { get; set; }
        public DbSet<LedgerEntry> ledger_entry { get; set; }
        public DbSet<BalanceSnapshot> balance_snapshot { get; set; }
        public AccountingDbContext(DbContextOptions<AccountingDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserBranch>()
            .HasKey(x => new { x.user_id, x.branch_id });

            modelBuilder.Ignore<IdentityPasskeyData>();

            modelBuilder.Entity<Company>().ToTable("company");

            modelBuilder.Entity<JournalEntryLine>()
    .HasOne(j => j.JournalEntry)
    .WithMany(e => e.JournalEntryLines)
    .HasForeignKey(j => j.journal_entry_id);

            modelBuilder.Entity<JournalEntryLine>()
                .HasOne(j => j.Account)
                .WithMany(a => a.JournalEntryLines)
                .HasForeignKey(j => j.account_id);

            modelBuilder.Entity<JournalEntry>()
                .HasOne(j => j.User)
                .WithMany()
                .HasForeignKey(j => j.created_by);
        }
    }
}
