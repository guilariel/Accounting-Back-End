using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services;
using Accounting.Infraestructure.EF;
using AutoMapper;
using MediatR;

namespace Accounting.Application.UseCases
{
    public record GetGeneralBalaneBranchQuery(GetGeneralBalanceBranchDto GetGeneralBalanceDto) : IRequest<GeneralBalanceDto>;
    public class GetGeneralBalaneBranchHandler : IRequestHandler<GetGeneralBalaneBranchQuery, GeneralBalanceDto>
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly GetServices _getServices;
        private readonly IMapper _mapper;
        public GetGeneralBalaneBranchHandler(AccountingUnitOfWork accountingUnitOfWork, GetServices getServices, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _getServices = getServices;
            _mapper = mapper;
        }
        public async Task<GeneralBalanceDto> Handle(GetGeneralBalaneBranchQuery request, CancellationToken cancellationToken)
        {
            Branch branch = await _getServices.GetBranch(request.GetGeneralBalanceDto.branch_name);
            BalanceSnapshot balanceSnapshot = await _accountingUnitOfWork.BalanceSnapshotRepository.GetBalanceSnapshotBranchAsync(
                branch.id
            ).GetOrThrowAsync("General Balance not found");
            GeneralBalanceDto generalBalanceDto = _mapper.Map<GeneralBalanceDto>(balanceSnapshot);
            generalBalanceDto.branch_name = branch.name;
            return generalBalanceDto;
        }
    }
    public record GetGeneralBalanceCompanyQuery(GetGeneralBalanceCompanyDto GetGeneralBalanceDto) : IRequest<GeneralBalanceDto>;
    public class GetGeneralBalanceCompanyHandler : IRequestHandler<GetGeneralBalanceCompanyQuery, GeneralBalanceDto>
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly GetServices _getServices;
        private readonly IMapper _mapper;
        public GetGeneralBalanceCompanyHandler(AccountingUnitOfWork accountingUnitOfWork, GetServices getServices, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _getServices = getServices;
            _mapper = mapper;
        }
        public async Task<GeneralBalanceDto> Handle(GetGeneralBalanceCompanyQuery request, CancellationToken cancellationToken)
        {
            Company company = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.GetGeneralBalanceDto.company_name).GetOrThrowAsync("Company not found");
            BalanceSnapshot balanceSnapshot = await _accountingUnitOfWork.BalanceSnapshotRepository.GetBalanceSnapshotCompanyAsync(company.id).GetOrThrowAsync("General Balance not found");
            GeneralBalanceDto generalBalanceDto = _mapper.Map<GeneralBalanceDto>(balanceSnapshot);
            generalBalanceDto.company_name = company.name;
            return generalBalanceDto;
        }
    }
}