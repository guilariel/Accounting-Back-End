using Accounting.Application.Extensions;
using Accounting.Infraestructure.EF;

namespace Accounting.Application.Services.LedgerServices.LedgerServices
{
    public interface ILedgerQueryServices
    {
        Task<LedgerEntry> GetLedgerByAccountAndDate(int accountId, DateTime date, CancellationToken cancellationToken);
    }
    public class LedgerQueryServices : ILedgerQueryServices
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        public LedgerQueryServices(AccountingUnitOfWork accountingUnitOfWork)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
        }

        public async Task<LedgerEntry> GetLedgerByAccountAndDate(int accountId, DateTime date, CancellationToken cancellationToken)
        {
            return await _accountingUnitOfWork.LedgerRepository.GetByAccountIdAndDate(accountId, date, cancellationToken).GetOrThrowAsync("Ledger entry not found");
        }
    }
}
