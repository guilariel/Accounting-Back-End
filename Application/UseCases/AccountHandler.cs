using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services;
using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL;
using AccountingDLL.DbEntities;
using AccountingDLL.Repositories;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Runtime.InteropServices;

namespace Accounting.Application.UseCases
{
    public record AddAccountCommand(AddAccountDto AccountDto) : IRequest;

    public class AddAccountHandler : IRequestHandler<AddAccountCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly AccountServices _accountServices;
        private readonly GetServices _getServices;
        public AddAccountHandler(AccountingUnitOfWork accountingUnitOfWork, AccountServices accountServices, GetServices getServices)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _accountServices = accountServices;
            _getServices = getServices;
        }
        public async Task Handle(AddAccountCommand request, CancellationToken cancellationToken)
        {
            Branch branch = await _getServices.GetBranch(request.AccountDto.branch_name);
            Account parentAccount = await _accountingUnitOfWork.AccountRepository.GetByNameAsync(request.AccountDto.parent_account_name);
            Account account = await _accountServices.MapAccount(request.AccountDto, parentAccount, branch.id);
            await _accountingUnitOfWork.AccountRepository.AddAsync(account);

            ActualBalance actualBalance = await _accountServices.CreateNewBalance(account.id);
            await _accountingUnitOfWork.BalanceRepository.AddAsync(actualBalance);
        }
    }

    public record GetAccountQuery(GetAccountDto GetAccountDto) : IRequest<AccountDto>;

    public class GetAccountHandler : IRequestHandler<GetAccountQuery, AccountDto>
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly AccountServices _accountServices;
        private readonly GetServices _getServices;
        public GetAccountHandler(AccountingUnitOfWork accountingUnitOfWork, AccountServices accountServices, GetServices getServices)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _accountServices = accountServices;
            _getServices = getServices;
        }
        public async Task<AccountDto> Handle(GetAccountQuery request, CancellationToken cancellationToken)
        {
            Branch branch = await _getServices.GetBranch(request.GetAccountDto.branch_name);
            Account account = await _getServices.GetAccount(request.GetAccountDto.name);
            ActualBalance actualBalance = await _getServices.GetActualBalance(account.id);
            AccountDto accountDto = await _accountServices.MapAccountDto(account, actualBalance.balance);
            return accountDto;
        }
    }
    public record GetCompanyAccountsQuery(string CompanyName) : IRequest<List<AccountDto>>;

    public class GetCompanyAccountsHandler : IRequestHandler<GetCompanyAccountsQuery, List<AccountDto>>
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly GetServices _getServices;
        private readonly IMapper _mapper;
        public GetCompanyAccountsHandler(AccountingUnitOfWork accountingUnitOfWork, GetServices getServices, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _getServices = getServices;
            _mapper = mapper;
        }
        public async Task<List<AccountDto>> Handle(GetCompanyAccountsQuery request, CancellationToken cancellationToken)
        {
            Company branch = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.CompanyName).GetOrThrowAsync("Company not found");
            List<Account> accounts = await _accountingUnitOfWork.AccountRepository.GetAllByBranchAsync(branch.id);
            List<AccountDto> accountDtos = _mapper.Map<List<AccountDto>>(accounts);
            foreach (Account account in accounts)
            {
                ActualBalance actualBalance = await _accountingUnitOfWork.BalanceRepository.GetByIdAsync(account.id).GetOrThrowAsync("Balance not found");
                account.balance = actualBalance.balance;
            }
            return accountDtos;
        }
    }
    public record DeleteAccountCommand(GetAccountDto AccountDto) : IRequest;
    public class DeleteAccountHandler : IRequestHandler<DeleteAccountCommand>
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly GetServices _getServices;
        public DeleteAccountHandler(AccountingUnitOfWork accountingUnitOfWork, GetServices getServices)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _getServices = getServices;
        }
        public async Task Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
        {
            Branch branch = await _getServices.GetBranch(request.AccountDto.branch_name);
            Account account = await _getServices.GetAccount(request.AccountDto.name);
            await _accountingUnitOfWork.AccountRepository.DeleteAsync(account);
        }
    }
    public record UpdateAccountCommand(UpdateAccountDto AccountDto) : IRequest;
    public class UpdateAccountHandler : IRequestHandler<UpdateAccountCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        private readonly ISpecification<Account> _accountSpecification;
        private readonly AccountServices _accountServices;
        private readonly GetServices _getServices;
        public UpdateAccountHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper, ISpecification<Account> accountSpecification, AccountServices accountServices, GetServices getServices)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
            _accountSpecification = accountSpecification;
            _getServices = getServices;
            _accountServices = accountServices;
        }
        public async Task Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            Branch branch = await _getServices.GetBranch(request.AccountDto.branch_name);
            Account account = await _getServices.GetAccount(request.AccountDto.name);
            account = _mapper.Map(request.AccountDto, account);
            if (!_accountSpecification.IsSatisfiedBy(account))
                throw new Exception("Account does not satisfy the specification");
            await _accountingUnitOfWork.AccountRepository.UpdateAsync(account);
        }
    }
    public record GetAccountBalanceQuery(GetAccountDto AccountDto) : IRequest<decimal>;
    public class GetAccountBalanceHandler : IRequestHandler<GetAccountBalanceQuery, decimal>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly AccountServices _accountServices;
        private readonly GetServices _getServices;
        private readonly ISpecification<Account> _accountSpecification;
        public GetAccountBalanceHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper, ISpecification<Account> accountSpecification, AccountServices accountServices, GetServices getServices)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _accountSpecification = accountSpecification;
            _getServices = getServices;
            _accountServices = accountServices;
        }
        public async Task<decimal> Handle(GetAccountBalanceQuery request, CancellationToken cancellationToken)
        {
            Branch branch = await _getServices.GetBranch(request.AccountDto.branch_name);
            Account account = await _getServices.GetAccount(request.AccountDto.name);
            ActualBalance actualBalance = await _getServices.GetActualBalance(account.id);
            return actualBalance.balance;
        }
    }
    public record GetEntryLinesByAccountQuery(GetAccountDto AccountDto) : IRequest<List<JournalEntryLinesDto>>;
    public class GetEntryLinesByAccountHandler : IRequestHandler<GetEntryLinesByAccountQuery, List<JournalEntryLinesDto>>
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AccountServices _accountServices;
        private readonly GetServices _getServices;
        public GetEntryLinesByAccountHandler(AccountingUnitOfWork accountingUnitOfWork, UserManager<IdentityUser> userManager, AccountServices accountServices, GetServices getServices)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _userManager = userManager;
            _getServices = getServices;
            _accountServices = accountServices;
        }
        public async Task<List<JournalEntryLinesDto>> Handle(GetEntryLinesByAccountQuery request, CancellationToken cancellationToken)
        {
            Branch branch = await _getServices.GetBranch(request.AccountDto.branch_name);
            Account account = await _getServices.GetAccount(request.AccountDto.name);
            List<JournalEntryLine> journalEntryLines = await _getServices.GetJournalEntryLinesByAccount(account.id);

            List<JournalEntryLinesDto> journalEntryLinesDtos = new List<JournalEntryLinesDto>();
            foreach (var journalEntryLine in journalEntryLines)
            {
                JournalEntry journalEntry = await _getServices.GetJournalEntry(journalEntryLine.journal_entry_id);
                IdentityUser user = await _userManager.FindByNameAsync(journalEntry.created_by).GetOrThrowAsync("User not found");
                JournalEntryLinesDto journalEntryLinesDto = await _accountServices.MapJournalEntryDto(journalEntryLine, branch.name, user.UserName, journalEntry.description, account.name);
                journalEntryLinesDtos.Add(journalEntryLinesDto);
            }
            return journalEntryLinesDtos;
        }
    }
    public record ChangeFundsAccountCommand(AddJournalEntryLineDto JournalEntryLineDto) : IRequest;
    public class ChangeFundsAccountHandler : IRequestHandler<ChangeFundsAccountCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly UserManager<IdentityUser> _userManager;
        public readonly ISpecification<JournalEntryLine> _specification;
        private readonly AccountServices _accountServices;
        private readonly GetServices _getServices;     
        public ChangeFundsAccountHandler(AccountingUnitOfWork accountingUnitOfWork, ISpecification<JournalEntryLine> journalEntryLineSpecification, UserManager<IdentityUser> userManager, AccountServices accountServices, GetServices getServices)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _specification = journalEntryLineSpecification;
            _userManager = userManager;
            _accountServices = accountServices;
            _getServices = getServices;
        }
        public async Task Handle(ChangeFundsAccountCommand request, CancellationToken cancellationToken)
        {
            IdentityUser user = await _userManager.FindByNameAsync(request.JournalEntryLineDto.created_by).GetOrThrowAsync("User not found");
            Branch branch = await _getServices.GetBranch(request.JournalEntryLineDto.branch_name);
            Company company = await _accountingUnitOfWork.CompanyRepository.GetByIdAsync(branch.company_id).GetOrThrowAsync("Company not found");
            Account account = await _getServices.GetAccount(request.JournalEntryLineDto.account_name);
            ActualBalance balance = await _getServices.GetActualBalance(account.id);
            balance.balance += request.JournalEntryLineDto.credit - request.JournalEntryLineDto.debit;
            balance.date = DateTime.UtcNow;

            JournalEntry journalEntry = new JournalEntry
            {
                branch_id = branch.id,
                created_by = user.Id,
                date = DateTime.UtcNow,
                description = request.JournalEntryLineDto.description
            };

            await _accountingUnitOfWork.JournalEntriesRepository.AddAsync(journalEntry);

            JournalEntryLine journalEntryLine = new JournalEntryLine
            {
                account_id = account.id,
                journal_entry_id = journalEntry.id,
                credit = request.JournalEntryLineDto.credit,
                debit = request.JournalEntryLineDto.debit
            };
            if (!_specification.IsSatisfiedBy(journalEntryLine))
                throw new Exception("Journal entry line does not satisfy the specification");
            await _accountingUnitOfWork.JournalEntryLinesRepository.AddAsync(journalEntryLine);

            LedgerEntry ledgerEntry = new LedgerEntry
            {
                account_id = account.id,
                journal_entry_line_id = journalEntryLine.id,
                entry_date = DateTime.UtcNow,
                running_balance = request.JournalEntryLineDto.credit - request.JournalEntryLineDto.debit,
            };

            await _accountingUnitOfWork.LedgerRepository.AddAsync(ledgerEntry);

            var branchBalanceSnapshot = await _accountingUnitOfWork.BalanceSnapshotRepository.GetBalanceSnapshotBranchAsync(branch.id);

            if (branchBalanceSnapshot == null)
            {
                var newBalanceSnapshot = new BalanceSnapshot
                {
                    branch_id = branch.id,
                    date = DateTime.UtcNow,
                    total_assets = request.JournalEntryLineDto.credit,
                    total_liabilities = request.JournalEntryLineDto.debit,
                    net_worth = request.JournalEntryLineDto.credit - request.JournalEntryLineDto.debit
                };

                await _accountingUnitOfWork.BalanceSnapshotRepository.AddAsync(newBalanceSnapshot);
            }
            else
            {
                branchBalanceSnapshot.total_assets += request.JournalEntryLineDto.credit;
                branchBalanceSnapshot.total_liabilities += request.JournalEntryLineDto.debit;
                branchBalanceSnapshot.net_worth += request.JournalEntryLineDto.credit - request.JournalEntryLineDto.debit;

                await _accountingUnitOfWork.BalanceSnapshotRepository.UpdateAsync(branchBalanceSnapshot);
            }

            var companyBalanceSnapshot = await _accountingUnitOfWork.BalanceSnapshotRepository.GetBalanceSnapshotCompanyAsync(company.id);

            if (companyBalanceSnapshot == null)
            {
                var newBalanceSnapshot = new BalanceSnapshot
                {
                    CompanyId = company.id,
                    date = DateTime.UtcNow,
                    total_assets = request.JournalEntryLineDto.credit,
                    total_liabilities = request.JournalEntryLineDto.debit,
                    net_worth = request.JournalEntryLineDto.credit - request.JournalEntryLineDto.debit
                };
                await _accountingUnitOfWork.BalanceSnapshotRepository.AddAsync(newBalanceSnapshot);
            } 
            else
            {
                companyBalanceSnapshot.total_assets += request.JournalEntryLineDto.credit;
                companyBalanceSnapshot.total_liabilities += request.JournalEntryLineDto.debit;
                companyBalanceSnapshot.net_worth += request.JournalEntryLineDto.credit - request.JournalEntryLineDto.debit;
                await _accountingUnitOfWork.BalanceSnapshotRepository.UpdateAsync(companyBalanceSnapshot);
            }

            await _accountingUnitOfWork.BalanceRepository.UpdateAsync(balance);
        }
    }
}

//obtener por tiempo