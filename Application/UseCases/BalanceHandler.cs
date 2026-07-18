using Accounting.Application.Dtos;
using Accounting.Application.Services.BalanceServices;
using Accounting.Application.Services.BranchServices;
using Accounting.Infraestructure.EF;
using AutoMapper;
using MediatR;

namespace Accounting.Application.UseCases
{
    public record GetGeneralBalanceBranchQuery(GetGeneralBalanceBranchDto GetGeneralBalanceDto) : IRequest<GeneralBalanceDto>;
    public class GetGeneralBalanceBranchHandler : IRequestHandler<GetGeneralBalanceBranchQuery, GeneralBalanceDto>
    {
        private readonly IBalanceSnapshotQueryService _balanceSnapshotQueryService;
        public GetGeneralBalanceBranchHandler(IBalanceSnapshotQueryService balanceSnapshotQueryService)
        {
            _balanceSnapshotQueryService = balanceSnapshotQueryService;
        }
        public async Task<GeneralBalanceDto> Handle(GetGeneralBalanceBranchQuery request, CancellationToken cancellationToken)
        {
            return await _balanceSnapshotQueryService.GetBranchBalance(request.GetGeneralBalanceDto, cancellationToken);
        }
    }
    public record GetGeneralBalanceCompanyQuery(GetGeneralBalanceCompanyDto GetGeneralBalanceDto) : IRequest<GeneralBalanceDto>;
    public class GetGeneralBalanceCompanyHandler : IRequestHandler<GetGeneralBalanceCompanyQuery, GeneralBalanceDto>
    {
        private readonly IBalanceSnapshotQueryService _balanceSnapshotQueryService;
        public GetGeneralBalanceCompanyHandler(IBalanceSnapshotQueryService balanceSnapshotQueryService)
        {
            _balanceSnapshotQueryService = balanceSnapshotQueryService;
        }
        public async Task<GeneralBalanceDto> Handle(GetGeneralBalanceCompanyQuery request, CancellationToken cancellationToken)
        {
            return await _balanceSnapshotQueryService.GetCompanyBalance(request.GetGeneralBalanceDto, cancellationToken);
        }
    }

    public record GetBalancesByBranchesQuery(List<BranchDto> Branches) : IRequest<List<GeneralBalanceDto>>;

    public class GetBalancesByBranchesHandler : IRequestHandler<GetBalancesByBranchesQuery, List<GeneralBalanceDto>>
    {
        private readonly IBalanceSnapshotQueryService _balanceSnapshotQueryService;
        public GetBalancesByBranchesHandler(IBalanceSnapshotQueryService balanceSnapshotQueryService)
        {
            _balanceSnapshotQueryService = balanceSnapshotQueryService;
        }

        public async Task<List<GeneralBalanceDto>> Handle(GetBalancesByBranchesQuery request, CancellationToken cancellationToken)
        {
            return await _balanceSnapshotQueryService.GetBalancesByBranchesAsync(request.Branches, cancellationToken);
        }
    }
}