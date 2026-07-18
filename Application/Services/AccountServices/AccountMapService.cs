using Accounting.Application.Dtos;
using Accounting.Domain;
using AccountingDLL.DbEntities;
using AutoMapper;

namespace Accounting.Application.Services.AccountServices
{
    public interface IAccountMapService
    {
        Task<Account> MapAccount(AddAccountDto accountDto, string parentAccount, int branchId);
        Task<AccountDto> MapAccountDto(Account account, decimal balance);
        Task<JournalEntryLinesDto> MapJournalEntryDto(JournalEntryLine journalEntryLine, string branchName, string createdBy, string description, string accountName);
    }
    public class AccountMapService : IAccountMapService
    {
        private readonly IMapper _mapper;
        private readonly ISpecification<Account> _accountSpecification;
        public AccountMapService(IMapper mapper, ISpecification<Account> accountSpecification)
        {
            _mapper = mapper;
            _accountSpecification = accountSpecification;
        }
        public async Task<Account> MapAccount(AddAccountDto accountDto, string parentAccount, int branchId)
        {
            var account = _mapper.Map<Account>(accountDto);
            account.branch_id = branchId;
            if (parentAccount != null)
                account.parent_account_id = parentAccount;

            if (!_accountSpecification.IsSatisfiedBy(account))
                throw new Exception("Account does not satisfy the specification");
            return account;
        }
        public async Task<AccountDto> MapAccountDto(Account account, decimal balance)
        {
            var accountDto = _mapper.Map<AccountDto>(account);
            return accountDto;
        }
        public async Task<JournalEntryLinesDto> MapJournalEntryDto(JournalEntryLine journalEntryLine,string branchName, string createdBy, string description,string accountName)
        {
            var journalEntryLinesDto = new JournalEntryLinesDto
            {
                branch_name = branchName,
                created_by = createdBy,
                date = DateTime.UtcNow,
                description = description,
                account_name = accountName,
                credit = journalEntryLine.credit,
                debit = journalEntryLine.debit
            };
            return journalEntryLinesDto;
        }
    }
}
