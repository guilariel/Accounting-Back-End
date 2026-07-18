using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services.BranchServices;
using Accounting.Application.Services.CompanyService;
using Accounting.Infraestructure.EF;
using Accounting.Infraestructure.Repositories;
using AutoMapper;
using MediatR;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Accounting.Application.Services.BalanceServices
{
    public interface IBalanceSnapshotQueryService
    {
        Task<List<GeneralBalanceDto>> GetBalancesByBranchesAsync(List<BranchDto> branchDtos, CancellationToken cancellationToken);
        Task<GeneralBalanceDto> GetBranchBalance(GetGeneralBalanceBranchDto getGeneralBalanceDto, CancellationToken cancellationToken);
        Task<GeneralBalanceDto> GetCompanyBalance(GetGeneralBalanceCompanyDto getGeneralBalanceDto, CancellationToken cancellationToken);
    }
    public class BalanceSnapshotQueryService : IBalanceSnapshotQueryService
    {
        private readonly IBalanceSnapshotRepository _balanceSnapshotRepository;
        private readonly IBranchQueryService _branchQueryService;
        private readonly ICompanyQueryService _companyQueryService;
        private readonly IMapper _mapper;
        public BalanceSnapshotQueryService(IBalanceSnapshotRepository balanceSnapshotRepository, IBranchQueryService branchQueryServices, ICompanyQueryService companyQueryService, IMapper mapper)
        {
            _balanceSnapshotRepository = balanceSnapshotRepository;
            _branchQueryService = branchQueryServices;
            _companyQueryService = companyQueryService;
            _mapper = mapper;
        }
        public async Task<List<GeneralBalanceDto>> GetBalancesByBranchesAsync(List<BranchDto> branchDtos, CancellationToken cancellationToken)
        {
            var names = branchDtos
             .Select(b => b.name)
             .ToList();

            var branchIds = (await _branchQueryService
                    .GetAllBranchesByNames(names, cancellationToken))
                    .Select(x => x.id)
                    .ToList();

            var balanceSnapshots = await GetBalanceSnapshotsByBranchesAsync(branchIds, cancellationToken);
            var balancesDtos = _mapper.Map<List<GeneralBalanceDto>>(balanceSnapshots);
            return balancesDtos;
        }
        public async Task<GeneralBalanceDto> GetBranchBalance(GetGeneralBalanceBranchDto getGeneralBalanceDto, CancellationToken cancellationToken)
        {
            var branch = await _branchQueryService.GetBranch(getGeneralBalanceDto.branch_name, cancellationToken);
            var balanceSnapshot = await GetBalanceSnapshotBranchAsync(branch.id, cancellationToken);
            var dto = _mapper.Map<GeneralBalanceDto>(balanceSnapshot);
            dto.branch_name = branch.name;
            return dto;
        }
        public async Task<GeneralBalanceDto> GetCompanyBalance(GetGeneralBalanceCompanyDto getGeneralBalanceDto, CancellationToken cancellationToken)
        {
            var company = await _companyQueryService.GetCompany(getGeneralBalanceDto.company_name, cancellationToken);
            var balanceSnapshot = await GetBalanceSnapshotCompanyAsync(company.id, cancellationToken);
            var dto = _mapper.Map<GeneralBalanceDto>(balanceSnapshot);
            dto.company_name = company.name;
            return dto;
        }
        private async Task<BalanceSnapshot> GetBalanceSnapshotBranchAsync(int branchId, CancellationToken cancellationToken)
        {
            return await _balanceSnapshotRepository.GetBalanceSnapshotBranchAsync(branchId, cancellationToken).GetOrThrowAsync("Balance snapshot not found");
        }
        private async Task<BalanceSnapshot> GetBalanceSnapshotCompanyAsync(int companyId, CancellationToken cancellationToken)
        {
            return await _balanceSnapshotRepository.GetBalanceSnapshotCompanyAsync(companyId, cancellationToken).GetOrThrowAsync("Balance snapshot not found");
        }
        private async Task<List<BalanceSnapshot>> GetBalanceSnapshotsByBranchesAsync(List<int> branchIds, CancellationToken cancellationToken)
        {
            return await _balanceSnapshotRepository.GetAllSnapshotsByBranchesAsync(branchIds, cancellationToken);
        }
    }
}
