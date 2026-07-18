using Accounting.Application.Dtos;
using Accounting.Application.Services.AccountServices;
using Accounting.Application.Services.BalanceServices;
using Accounting.Application.Services.BranchServices;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using AutoMapper;
using MediatR;

namespace Accounting.Application.UseCases.AccountHandlers
{
    public record GetAllBalancesQuery(List<AccountDto> Accounts) : IRequest<List<BalanceDto>>;
    public class GetAllBalancesHandler : IRequestHandler<GetAllBalancesQuery, List<BalanceDto>>
    {
        private readonly IBalanceQueryService _balanceQueryService;
        public GetAllBalancesHandler(IBalanceQueryService balanceQueryService)
        {
            _balanceQueryService = balanceQueryService;
        }

        public async Task<List<BalanceDto>> Handle(GetAllBalancesQuery request, CancellationToken cancellationToken)
        {
            return await _balanceQueryService.GetAllBalances(request.Accounts, cancellationToken);
        }
    }
    public record GetAccountBalanceQuery(GetAccountDto AccountDto) : IRequest<decimal>;
    public class GetAccountBalanceHandler : IRequestHandler<GetAccountBalanceQuery, decimal>
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IBranchQueryService _branchQueryService;
        private readonly IAccountQueryServices _accountQueryServices;
        private readonly IBalanceQueryService _balanceQueryServices;
        public GetAccountBalanceHandler(
            AccountingUnitOfWork accountingUnitOfWork,
            IBranchQueryService branchQueryService,
            IAccountQueryServices accountQueryServices,
            IBalanceQueryService balanceQueryService)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _branchQueryService = branchQueryService;
            _accountQueryServices = accountQueryServices;
            _balanceQueryServices = balanceQueryService;
        }
        public async Task<decimal> Handle(GetAccountBalanceQuery request, CancellationToken cancellationToken)
        {
            Branch branch = await _branchQueryService.GetBranch(request.AccountDto.branch_name, cancellationToken);
            Account account = await _accountQueryServices.GetAccount(request.AccountDto.name, branch.id, cancellationToken);
            ActualBalance actualBalance = await _balanceQueryServices.GetActualBalance(account.id, cancellationToken);
            return actualBalance.balance;
        }
    }
}
