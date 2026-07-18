using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services.AccountServices;
using Accounting.Application.Services.BranchServices;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using AutoMapper;
using MediatR;

namespace Accounting.Application.Services.BalanceServices
{
    public interface IBalanceQueryService
    {
        Task<ActualBalance> GetActualBalance(int id, CancellationToken cancellationToken);
        Task<List<BalanceDto>> GetAllBalances(List<AccountDto> accounts, CancellationToken cancellationToken);
    }

    public class BalanceQueryService : IBalanceQueryService
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IBranchQueryService _branchQueryService;
        private readonly IAccountQueryServices _accountQueryServices;
        private readonly IMapper _mapper;
        public BalanceQueryService(AccountingUnitOfWork accountingUnitOfWork, IBranchQueryService branchQueryService, IAccountQueryServices accountQueryServices, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _branchQueryService = branchQueryService;
            _accountQueryServices = accountQueryServices;
            _mapper = mapper;
        }
        public async Task<ActualBalance> GetActualBalance(int id, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.BalanceRepository.GetByAccountIdAsync(id, cancellationToken).GetOrThrowAsync("Balance not found");
        }
        public async Task<List<BalanceDto>> GetAllBalances(List<AccountDto> accounts, CancellationToken cancellationToken)
        {
            var accountNames = accounts.Select(n => n.name).ToList();
            var branchNames = accounts.Select(n => n.branch_name).ToList();
            List<int> branchIds = await _accountingUnitOfWork.BranchRepository.GetBranchesIds(branchNames, cancellationToken);
            List<int> accountIds = await _accountingUnitOfWork.AccountRepository.GetIdsByAccountDtos(accountNames, branchIds, cancellationToken);
            List<ActualBalance> balances = await _accountingUnitOfWork.BalanceRepository.GetBalancesByAccountIds(accountIds, cancellationToken);
            return _mapper.Map<List<BalanceDto>>(balances);
        }
    }
}
