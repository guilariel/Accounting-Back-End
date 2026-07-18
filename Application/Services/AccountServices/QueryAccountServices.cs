using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services.BalanceServices;
using Accounting.Application.Services.BranchServices;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.Services.AccountServices
{
    public interface IAccountQueryServices
    {
        Task<AccountDto> GetAccountDto(GetAccountDto getAccountDto, CancellationToken cancellationToken);
        Task<List<AccountDto>> GetCompanyAccounts(string companyName, CancellationToken cancellationToken);
        Task<List<AccountDto>> GetAccountsByUserAndBranches(GetAllAccountsByUserAndBranchesDto userAndBranchesDto, CancellationToken cancellationToken);
        Task<Account> GetAccount(int id, CancellationToken cancellationToken);
        Task<Account> GetAccount(string name, CancellationToken cancellationToken);
        Task<Account> GetAccount(string name, int branch_id, CancellationToken cancellationToken);
    }
    public class QueryAccountServices : IAccountQueryServices
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IAccountMapService _accountMapServices;
        private readonly IBranchQueryService _branchQueryService;
        private readonly IBalanceQueryService _balanceQueryService;
        private readonly IMapper _mapper;
        public QueryAccountServices(AccountingUnitOfWork accountingUnitOfWork, IAccountMapService accountMapService, IMapper mapper, IBranchQueryService branchQueryService, IBalanceQueryService balanceQueryService)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _accountMapServices = accountMapService;
            _mapper = mapper;
            _branchQueryService = branchQueryService;
            _balanceQueryService = balanceQueryService;
        }

        public async Task<AccountDto> GetAccountDto(GetAccountDto getAccountDto, CancellationToken cancellationToken)
        {
            var branch = await _branchQueryService.GetBranch(getAccountDto.branch_name, cancellationToken);
            var account = await GetAccount(getAccountDto.name, branch.id, cancellationToken);
            var actualBalance = await _balanceQueryService.GetActualBalance(account.id, cancellationToken);
            var accountDto = await _accountMapServices.MapAccountDto(account, actualBalance.balance);
            return accountDto;
        }
        public async Task<List<AccountDto>> GetCompanyAccounts(string companyName, CancellationToken cancellationToken)
        {
            var branch = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(companyName, cancellationToken).GetOrThrowAsync("Company not found");
            var accounts = await _accountingUnitOfWork.AccountRepository.GetAllBalancesByBranchAsync(branch.id, cancellationToken);
            var accountDtos = _mapper.Map<List<AccountDto>>(accounts);
            return accountDtos;
        }
        public async Task<List<AccountDto>> GetAccountsByUserAndBranches(GetAllAccountsByUserAndBranchesDto userAndBranchesDto, CancellationToken cancellationToken)
        {
            var branchesIds = await _accountingUnitOfWork.BranchRepository.GetBranchesIds(userAndBranchesDto.branches, cancellationToken);
            var accounts = await _accountingUnitOfWork.AccountRepository.GetAccountsByBranchesIds(branchesIds, cancellationToken);
            var accountDtos = _mapper.Map<List<AccountDto>>(accounts);
            return accountDtos;
        }
        public async Task<Account> GetAccount(int id, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.AccountRepository.GetByIdAsync(id, cancellationToken).GetOrThrowAsync("Account not found");
        }
        public async Task<Account> GetAccount(string name, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.AccountRepository.GetByNameAsync(name, cancellationToken).GetOrThrowAsync("Account not found");
        }
        public async Task<Account> GetAccount(string name, int branch_id, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.AccountRepository.GetByNameAndBranchIdAsync(name, branch_id, cancellationToken).GetOrThrowAsync("Account not found");
        }

    }
}