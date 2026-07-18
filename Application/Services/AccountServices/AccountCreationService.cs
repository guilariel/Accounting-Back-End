using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services.BranchServices;
using Accounting.Infraestructure.EF;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.Services.AccountServices.AccountServices
{
    public interface IAccountCreationService
    {
        Task CreateAccount(AddAccountDto accountDto, CancellationToken cancellationToken);
        Task CreateInitialBalance(int accountId, CancellationToken cancellationToken);
        Task AssignUserRole(UserRole userRole, CancellationToken cancellationToken);
        Task AssingUserToBranch(IdentityUser user, Branch branch, UserRole userRole, CancellationToken cancellationToken);
    }
    public class AccountCreationService
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IAccountMapService _accountServices;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IBranchQueryService _branchQueryService;
        private readonly IMapper _mapper;
        public AccountCreationService(AccountingUnitOfWork accountingUnitOfWork, IAccountMapService accountServices, IMapper mapper, UserManager<IdentityUser> userManager)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _accountServices = accountServices;
            _mapper = mapper;
            _userManager = userManager;
        }
        public async Task CreateAccount(AddAccountDto accountDto, CancellationToken cancellationToken)
        {
            var branch = await _branchQueryService.GetBranch(accountDto.branch_name, cancellationToken);
            var user = await _userManager.FindByNameAsync(accountDto.parent_account_name).GetOrThrowAsync("user not found");
            var account = await _accountServices.MapAccount(accountDto, user.Id, branch.id);
            var userRole = _mapper.Map<UserRole>(accountDto);

            await _accountingUnitOfWork.AccountRepository.AddAsync(account, cancellationToken);
            await CreateInitialBalance(account.id, cancellationToken);
            await AssignUserRole(userRole, cancellationToken);
            await AssingUserToBranch(user, branch, userRole, cancellationToken);
        }
        public async Task CreateInitialBalance(int accountId, CancellationToken cancellationToken)
        {
            var balance = new ActualBalance
            {
                account_id = accountId,
                balance = 0,
                date = DateTime.UtcNow
            };
            await _accountingUnitOfWork.BalanceRepository.AddAsync(balance, cancellationToken);
        }
        public async Task AssignUserRole(UserRole userRole, CancellationToken cancellationToken)
        {
            await _accountingUnitOfWork.UserRolesRepository.AddAsync(userRole, cancellationToken);
        }
        public async Task AssingUserToBranch(IdentityUser user, Branch branch, UserRole userRole, CancellationToken cancellationToken)
        {
            var userBranch = _mapper.Map<UserBranch>((user, branch, userRole));
            await _accountingUnitOfWork.UserBranchRepository.AddAsync(userBranch, cancellationToken);
        }
    }
}
