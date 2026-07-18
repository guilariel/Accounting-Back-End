using Accounting.Application.Extensions;
using Accounting.Infraestructure.EF;

namespace Accounting.Application.Services.BranchServices
{
    public interface IBranchQueryService
    {
        Task<Branch> GetBranch(int id, CancellationToken cancellationToken);
        Task<Branch> GetBranch(string name, CancellationToken cancellationToken);
        Task<List<Branch>> GetAllBranchesByNames(List<string> names, CancellationToken cancellationToken);
    }
    public class BranchQueryService : IBranchQueryService
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        public BranchQueryService(AccountingUnitOfWork accountingUnitOfWork)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
        }
        public async Task<Branch> GetBranch(int id, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.BranchRepository.GetByIdAsync(id, cancellationToken).GetOrThrowAsync("Branch not found");
        }
        public async Task<Branch> GetBranch(string name, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.BranchRepository.GetByNameAsync(name, cancellationToken).GetOrThrowAsync("Branch not found");
        }
        public async Task<List<Branch>> GetAllBranchesByNames(List<string> names, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.BranchRepository.GetAllByNames(names, cancellationToken);
        }
    }
}