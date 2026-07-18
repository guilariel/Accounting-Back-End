using Accounting.Application.Dtos;
using Accounting.Application.Services.BalanceServices;
using Accounting.Application.Services.BranchServices;
using Accounting.Infraestructure.Repositories;
using AccountingDLL.Repositories;

namespace Accounting.Application.Services.AccountServices
{
    public interface IDeleteAccountService
    {
        Task DeleteAccount(GetAccountDto AccountDto, CancellationToken cancellationToken);
    }
    public class DeleteAccountService : IDeleteAccountService
    {
        private readonly IBranchQueryService _branchQueryService;
        private readonly IAccountRepository _accountRepository;
        private readonly IAccountQueryServices _accountQueryServices;
        public DeleteAccountService(IBranchQueryService branchQueryService, IAccountRepository accountRepository, IAccountQueryServices accountQueryServices)
        {
            _branchQueryService = branchQueryService;
            _accountRepository = accountRepository;
            _accountQueryServices = accountQueryServices;
        }
        public async Task DeleteAccount(GetAccountDto accountDto, CancellationToken cancellationToken)
        {
            var branch = await _branchQueryService.GetBranch(accountDto.branch_name, cancellationToken);
            var account = await _accountQueryServices.GetAccount(accountDto.name, branch.id, cancellationToken);
            await _accountRepository.DeleteAsync(account, cancellationToken);
        }
    }
}
