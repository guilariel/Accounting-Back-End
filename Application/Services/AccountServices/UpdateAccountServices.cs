using Accounting.Application.Dtos;
using Accounting.Application.Services.BranchServices;
using Accounting.Domain;
using AccountingDLL.DbEntities;
using AccountingDLL.Repositories;

namespace Accounting.Application.Services.AccountServices
{
    public interface IUpdateAccountService
    {
        Task UpdateAsync(UpdateAccountDto accountDto, CancellationToken cancellationToken);
    }
    public class UpdateAccountService : IUpdateAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ISpecification<Account> _accountSpecification;
        private readonly IBranchQueryService _branchQueryService;
        private readonly IAccountQueryServices _accountQueryServices;
        public UpdateAccountService(IAccountRepository accountRepository, ISpecification<Account> accountSpecification, IBranchQueryService branchQueryService, IAccountQueryServices accountQueryServices)
        {
            _accountRepository = accountRepository;
            _accountSpecification = accountSpecification;
            _branchQueryService = branchQueryService;
            _accountQueryServices = accountQueryServices;
        }
        public async Task UpdateAsync(UpdateAccountDto accountDto, CancellationToken cancellationToken)
        {
            var branch = await _branchQueryService.GetBranch(accountDto.branch_name, cancellationToken);
            var account = await _accountQueryServices.GetAccount(accountDto.name, branch.id, cancellationToken);
            account.name = accountDto.newName;
            account.type = accountDto.type;
            account.isactive = accountDto.isactive;
            account.nature = accountDto.nature;
            if (!_accountSpecification.IsSatisfiedBy(account))
                throw new InvalidOperationException("Account does not satisfy the specification");
            await _accountRepository.UpdateAsync(account, cancellationToken);
        }
    }
}