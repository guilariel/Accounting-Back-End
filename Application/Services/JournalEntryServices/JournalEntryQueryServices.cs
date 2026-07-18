using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services.AccountServices;
using Accounting.Application.Services.BranchServices;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using MediatR;

namespace Accounting.Application.Services.JournalEntryServices
{
    public interface IJournalEntryQueryService
    {
        Task<JournalEntryLine> GetJournalEntryLineById(int id, CancellationToken cancellationToken);
        Task<List<JournalEntryLine>> GetJournalEntryLinesByAccount(int accountId, CancellationToken cancellationToken);
        Task<JournalEntry> GetJournalEntry(int id, CancellationToken cancellationToken);
        Task<LedgerEntry> GetLedgerByAccount(int accountId, CancellationToken cancellationToken);
        Task<List<JournalEntryLinesDto>> GetAllJournalEntryLinesByAccount(GetAccountDto accountDto, CancellationToken cancellationToken);
    }
    public class JournalEntryQueryService : IJournalEntryQueryService
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IBranchQueryService _branchQueryService;
        private readonly IAccountMapService _accountMapServices;
        private readonly IAccountQueryServices _accountQueryServices;
        public JournalEntryQueryService(AccountingUnitOfWork accountingUnitOfWork, IBranchQueryService branchQueryService, IAccountMapService accountMapServices, IAccountQueryServices accountQueryServices)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _branchQueryService = branchQueryService;
            _accountMapServices = accountMapServices;
            _accountQueryServices = accountQueryServices;
        }

        public async Task<JournalEntryLine> GetJournalEntryLineById(int id, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.JournalEntryLinesRepository.GetByIdAsync(id, cancellationToken).GetOrThrowAsync("Journal entry line not found");
        }
        public async Task<List<JournalEntryLine>> GetJournalEntryLinesByAccount(int accountId, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.JournalEntryLinesRepository.GetAllByAccountId(accountId, cancellationToken);
        }

        public async Task<JournalEntry> GetJournalEntry(int id, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.JournalEntriesRepository.GetByIdAsync(id, cancellationToken).GetOrThrowAsync("journal entry not found");
        }

        public async Task<LedgerEntry> GetLedgerByAccount(int accountId, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.LedgerRepository.GetLatestByAccountId(accountId, cancellationToken).GetOrThrowAsync("Ledger entry not found");
        }

        public async Task<List<JournalEntryLinesDto>> GetAllJournalEntryLinesByAccount(GetAccountDto accountDto, CancellationToken cancellationToken)
        {
            Branch branch = await _branchQueryService.GetBranch(accountDto.branch_name, cancellationToken);
            Account account = await _accountQueryServices.GetAccount(accountDto.name, branch.id, cancellationToken);
            var journalEntryLines = await _accountingUnitOfWork.JournalEntryLinesRepository.GetEntryLinesByAccount(account.id, branch.id, cancellationToken);

            List<JournalEntryLinesDto> journalEntryLinesDtos = new List<JournalEntryLinesDto>();
            foreach (var journalEntryLine in journalEntryLines)
            {
                JournalEntryLinesDto journalEntryLinesDto = await _accountMapServices.MapJournalEntryDto(journalEntryLine, branch.name, journalEntryLine.JournalEntry.User.UserName, journalEntryLine.JournalEntry.description, account.name);
                journalEntryLinesDtos.Add(journalEntryLinesDto);
            }
            return journalEntryLinesDtos;
        }
    }
}
