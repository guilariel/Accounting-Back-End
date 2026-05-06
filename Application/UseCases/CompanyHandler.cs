using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Infraestructure.EF;
using AccountingDLL;
using AccountingDLL.DbEntities;
using AutoMapper;
using MediatR;

namespace Accounting.Application.UseCases
{
    public record AddCompanyCommand(AddCompanyDto CompanyDto) : IRequest;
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
            Company company = _mapper.Map<Company>(request.CompanyDto);
            await _accountingUnitOfWork.CompanyRepository.AddAsync(company);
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
            var company = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.CompanyName).GetOrThrowAsync("Company not found");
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
            var company = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.CompanyName).GetOrThrowAsync("Company not found");
            await _accountingUnitOfWork.CompanyRepository.DeleteAsync(company);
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
            var company = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.CompanyDto.name).GetOrThrowAsync("Company not found");
            company.name = request.CompanyDto.name;
            company.cuit = request.CompanyDto.cuit;
            await _accountingUnitOfWork.CompanyRepository.UpdateAsync(company);
        }
    }
}