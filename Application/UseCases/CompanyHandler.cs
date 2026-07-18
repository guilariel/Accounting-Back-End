using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Infraestructure.EF;
using AccountingDLL;
using AccountingDLL.DbEntities;
using AutoMapper;
using MediatR;

namespace Accounting.Application.UseCases
{
    public record AddCompanyCommand(string companyName) : IRequest;
    public class AddCompanyHandler : IRequestHandler<AddCompanyCommand>
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public AddCompanyHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }

        public async Task Handle(AddCompanyCommand request, CancellationToken cancellationToken)
        {
            Company company = new Company
            {
                name = request.companyName,
                start_date = DateTime.UtcNow
            };
            var random = new Random();
            company.cuit = random.NextInt64(20000000000, 30999999999).ToString(); 
            company.start_date = DateTime.UtcNow;
            await _accountingUnitOfWork.CompanyRepository.AddAsync(company, cancellationToken);
        }
    }
    public record GetCompanyQuery(string CompanyName) : IRequest<CompanyDto>;

    public class GetCompanyHandler : IRequestHandler<GetCompanyQuery, CompanyDto>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public GetCompanyHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }
        public async Task<CompanyDto> Handle(GetCompanyQuery request, CancellationToken cancellationToken)
        {
            var company = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.CompanyName, cancellationToken).GetOrThrowAsync("Company not found");
            CompanyDto companyDto = _mapper.Map<CompanyDto>(company);
            return companyDto;
        }
    }

    public record DeleteCompanyCommand(string CompanyName) : IRequest;

    public class DeleteCompanyHandler : IRequestHandler<DeleteCompanyCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public DeleteCompanyHandler(AccountingUnitOfWork accountingUnitOfWork)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
        }
        public async Task Handle(DeleteCompanyCommand request, CancellationToken cancellationToken)
        {
            var company = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.CompanyName, cancellationToken).GetOrThrowAsync("Company not found");
            await _accountingUnitOfWork.CompanyRepository.DeleteAsync(company, cancellationToken);
        }
    }
    public record UpdateCompanyCommand(UpdateCompanyDto CompanyDto) : IRequest;
    public class UpdateCompanyHandler : IRequestHandler<UpdateCompanyCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public UpdateCompanyHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }
        public async Task Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
        {
            var company = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.CompanyDto.name, cancellationToken).GetOrThrowAsync("Company not found");
            company.name = request.CompanyDto.newName;
            await _accountingUnitOfWork.CompanyRepository.UpdateAsync(company, cancellationToken);
        }
    }
    public record GetCompaniesByBranchesQuery(List<BranchDto> BranchDtos) : IRequest<List<CompanyDto>>;
    public class GetCompaniesByBranchesHandler : IRequestHandler<GetCompaniesByBranchesQuery, List<CompanyDto>>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public GetCompaniesByBranchesHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }
        public async Task<List<CompanyDto>> Handle(GetCompaniesByBranchesQuery request, CancellationToken cancellationToken)
        {
            List<Branch> branches = _mapper.Map<List<Branch>>(request.BranchDtos);
            List<Company> companies = await _accountingUnitOfWork.CompanyRepository.GetByCompanyIdsOfBranches(branches,cancellationToken);
            List<CompanyDto> companyDtos = _mapper.Map<List<CompanyDto>>(companies);
            return companyDtos;
        }
    }
    public record GetAllCompaniesQuery() : IRequest<List<CompanyDto>>;
    public class GetAllCompaniesHandler : IRequestHandler<GetAllCompaniesQuery, List<CompanyDto>>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public GetAllCompaniesHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }
        public async Task<List<CompanyDto>> Handle(GetAllCompaniesQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Company> companies = await _accountingUnitOfWork.CompanyRepository.GetAllAsync(cancellationToken);
            List<CompanyDto> companyDtos = _mapper.Map<List<CompanyDto>>(companies);
            return companyDtos;
        }
    }
}