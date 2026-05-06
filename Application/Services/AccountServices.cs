using Accounting.Application.Dtos;
using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using AutoMapper;
using MediatR;
using System.Security.Principal;

namespace Accounting.Application.Services
{
    public interface IAccountService
    {
        Task<Account> MapAccount(AccountDto accountDto, int branchId);
    }
    public class AccountServices
    {
        private readonly IMapper _mapper;
        private readonly ISpecification<Account> _accountSpecification;
        public AccountServices(IMapper mapper, ISpecification<Account> accountSpecification)
        {
            _mapper = mapper;
            _accountSpecification = accountSpecification;
        }
        public async Task<Account> MapAccount(AddAccountDto accountDto, Account parentAccount, int branchId)
        {
            Account account = _mapper.Map<Account>(accountDto);
            account.branch_id = branchId;
            if (parentAccount != null)
                account.parent_account_id = parentAccount.id;

            if (!_accountSpecification.IsSatisfiedBy(account))
                throw new Exception("Account does not satisfy the specification");
            return account;
        }
        public async Task<AccountDto> MapAccountDto(Account account, decimal balance)
        {
            AccountDto accountDto = _mapper.Map<AccountDto>(account);
            accountDto.balance = balance;
            return accountDto;
        }
        public async Task<ActualBalance> CreateNewBalance(int accountId)
        {
            ActualBalance actualBalance = new ActualBalance
            {
                account_id = accountId,
                balance = 0,
                date = DateTime.UtcNow
            };
            return actualBalance;
        }
        public async Task<JournalEntryLinesDto> MapJournalEntryDto(JournalEntryLine journalEntryLine,string branchName, string createdBy, string description,string accountName)
        {
            JournalEntryLinesDto journalEntryLinesDto = new JournalEntryLinesDto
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
