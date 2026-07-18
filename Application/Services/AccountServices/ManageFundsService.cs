using Accounting.Application.Dtos;
using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.AccountServices
{
    public interface IManageFundsService
    {
        Task ChangeFunds(AddJournalEntryLineDto journalEntryDto, CancellationToken cancellationToken);
    }
    public class ManageFundsService : IManageFundsService
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ISpecification<JournalEntryLine> _specification;
        private readonly IDbContextFactory<AccountingDbContext> _contextFactory;
        private readonly IMapper _mapper;
        public ManageFundsService(IMapper mapper, IDbContextFactory<AccountingDbContext> contextFactory, AccountingUnitOfWork accountingUnitOfWork, ISpecification<JournalEntryLine> journalEntryLineSpecification, UserManager<IdentityUser> userManager)
        {
            _mapper = mapper;
            _accountingUnitOfWork = accountingUnitOfWork;
            _specification = journalEntryLineSpecification;
            _contextFactory = contextFactory;
            _userManager = userManager;
        }

        public async Task ChangeFunds(AddJournalEntryLineDto journalEntryDto, CancellationToken cancellationToken)
        {
            await using var context1 =
                await _contextFactory.CreateDbContextAsync();

            await using var context2 =
                await _contextFactory.CreateDbContextAsync();

            var userTask = _userManager.FindByNameAsync(journalEntryDto.created_by);
            var branchTask = context1.branch.AsNoTracking().FirstOrDefaultAsync(a => a.name == journalEntryDto.branch_name);
            var accountTask = context2.account.AsNoTracking().FirstOrDefaultAsync(a => a.name == journalEntryDto.account_name);

            await Task.WhenAll(userTask, branchTask, accountTask);

            var user = await userTask;
            var branch = await branchTask;
            var account = await accountTask;

            var companyTask = context1.company.AsNoTracking().FirstOrDefaultAsync(a => a.id == branch.company_id);
            var balanceTask = context2.balance.AsNoTracking().FirstOrDefaultAsync(a => a.account_id == account.id);

            await Task.WhenAll(companyTask, balanceTask);

            var company = await companyTask;
            var balance = await balanceTask;

            var actualizedBalance = await ChangeBalance(balance, journalEntryDto, cancellationToken);
            var journalEntry = await CreateJournalEntry(branch, user, journalEntryDto, cancellationToken);
            var journalEntryLine = await CreateJournalEntryLine(account, journalEntry, journalEntryDto, cancellationToken);
            await ExecuteSnapshotsAsync(branch, company, journalEntryDto, cancellationToken);
            await CreateLedgerEntry(account, journalEntryLine, journalEntryDto, cancellationToken);
        }

        private async Task UpdateBalanceSnapshotAsync<T>(T owner, BalanceSnapshot? snapshot, AddJournalEntryLineDto dto, CancellationToken cancellationToken)
        {
            if (snapshot == null)
            {
                await _accountingUnitOfWork.BalanceSnapshotRepository
                    .AddAsync(_mapper.Map<BalanceSnapshot>((owner, dto)), cancellationToken);

                return;
            }

            snapshot.total_assets += dto.credit;
            snapshot.total_liabilities += dto.debit;
            snapshot.net_worth += dto.credit - dto.debit;

            await _accountingUnitOfWork.BalanceSnapshotRepository
                .UpdateAsync(snapshot, cancellationToken);
        }
        private async Task ExecuteSnapshotsAsync(Branch branch, Company company, AddJournalEntryLineDto journalEntryDto, CancellationToken cancellationToken)
        {
            await UpdateBalanceSnapshotAsync(branch,
                await _accountingUnitOfWork.BalanceSnapshotRepository
                .GetBalanceSnapshotBranchAsync(branch.id, cancellationToken),
                journalEntryDto,
                cancellationToken);

            await UpdateBalanceSnapshotAsync(company,
                 await _accountingUnitOfWork.BalanceSnapshotRepository
                 .GetBalanceSnapshotCompanyAsync(company.id, cancellationToken),
                 journalEntryDto,
                 cancellationToken);
        }
        private async Task<ActualBalance> ChangeBalance(ActualBalance balance, AddJournalEntryLineDto journalEntryDto, CancellationToken cancellationToken)
        {
            balance.balance += journalEntryDto.credit - journalEntryDto.debit;
            balance.date = DateTime.UtcNow;

            await _accountingUnitOfWork.BalanceRepository.UpdateAsync(balance, cancellationToken);

            return balance;
        }
        private async Task<JournalEntry> CreateJournalEntry(Branch branch, IdentityUser user, AddJournalEntryLineDto journalEntryDto, CancellationToken cancellationToken)
        {
            var journalEntry = _mapper.Map<JournalEntry>((branch, user, journalEntryDto.description));
            await _accountingUnitOfWork.JournalEntriesRepository.AddAsync(journalEntry, cancellationToken);
            return journalEntry;
        }
        private async Task<JournalEntryLine> CreateJournalEntryLine(Account account, JournalEntry journalEntry, AddJournalEntryLineDto journalEntryDto, CancellationToken cancellationToken)
        {
            var journalEntryLine = _mapper.Map<JournalEntryLine>((account, journalEntry, journalEntryDto));
            if (!_specification.IsSatisfiedBy(journalEntryLine))
                throw new Exception("Journal entry line does not satisfy the specification");
            await _accountingUnitOfWork.JournalEntryLinesRepository.AddAsync(journalEntryLine, cancellationToken);
            return journalEntryLine;
        }
        private async Task CreateLedgerEntry(Account account, JournalEntryLine journalEntryLine, AddJournalEntryLineDto journalEntryDto, CancellationToken cancellationToken)
        {
            var ledgerEntry = _mapper.Map<LedgerEntry>((account, journalEntryLine, journalEntryDto));
            await _accountingUnitOfWork.LedgerRepository.AddAsync(ledgerEntry, cancellationToken);
        }
    }
}
