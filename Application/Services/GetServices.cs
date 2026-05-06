using Accounting.Application.Extensions;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using System.Security.Principal;

namespace Accounting.Application.Services
{
    public interface IGetExtensions
    {
    }
    public class GetServices
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        public GetServices(AccountingUnitOfWork accountingUnitOfWork)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
        }
        public async Task<Branch> GetBranch(int id)
        {
            return await _accountingUnitOfWork.BranchRepository.GetByIdAsync(id).GetOrThrowAsync("Branch not found");
        }
        public async Task<Branch> GetBranch(string name)
        {
            return await _accountingUnitOfWork.BranchRepository.GetByNameAsync(name).GetOrThrowAsync("Branch not found");
        }

        public async Task<Account> GetAccount(int id)
        {
            return await _accountingUnitOfWork.AccountRepository.GetByIdAsync(id).GetOrThrowAsync("Account not found");
        }
        public async Task<Account> GetAccount(string name)
        {
            return await _accountingUnitOfWork.AccountRepository.GetByNameAsync(name).GetOrThrowAsync("Account not found");
        }

        public async Task<ActualBalance> GetActualBalance(int id)
        {
            return await _accountingUnitOfWork.BalanceRepository.GetByAccountIdAsync(id).GetOrThrowAsync("Balance not found");
        }

        public async Task<JournalEntryLine> GetJournalEntryLineById(int id)
        {
            return await _accountingUnitOfWork.JournalEntryLinesRepository.GetByIdAsync(id).GetOrThrowAsync("Journal entry line not found");
        }
        public async Task<List<JournalEntryLine>> GetJournalEntryLinesByAccount(int accountId)
        {
            return await _accountingUnitOfWork.JournalEntryLinesRepository.GetAllByAccountId(accountId);
        }

        public async Task<JournalEntry> GetJournalEntry(int id)
        {
            return await _accountingUnitOfWork.JournalEntriesRepository.GetByIdAsync(id).GetOrThrowAsync("journal entry not found");
        }

        public async Task<LedgerEntry> GetLedgerByAccount(int accountId)
        {
            return await _accountingUnitOfWork.LedgerRepository.GetLatestByAccountId(accountId).GetOrThrowAsync("Ledger entry not found");
        }
        public async Task<LedgerEntry> GetLedgerByAccountAndDate(int accountId, DateTime date)
        {
            return await _accountingUnitOfWork.LedgerRepository.GetByAccountIdAndDate(accountId, date).GetOrThrowAsync("Ledger entry not found");
        }
    }
}