using Accounting.Application.Extensions;
using Accounting.Infraestructure.EF;

namespace Accounting.Application.Services.CompanyService
{
    public interface ICompanyQueryService
    { 
        Task<Company> GetCompany(int id, CancellationToken cancellationToken);
        Task<Company> GetCompany(string name, CancellationToken cancellationToken);
    }

    public class CompanyQueryService : ICompanyQueryService
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        public CompanyQueryService(AccountingUnitOfWork accountingUnitOfWork)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
        }
        public async Task<Company> GetCompany(int id, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.CompanyRepository.GetByIdAsync(id, cancellationToken).GetOrThrowAsync("Company not found");
        }
        public async Task<Company> GetCompany(string name, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(name, cancellationToken).GetOrThrowAsync("Company not found");
        }
    }
}
