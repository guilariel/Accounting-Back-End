using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services;
using Accounting.Application.Services.AccountServices;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using MediatR;

namespace Accounting.Application.UseCases.AccountHandlers
{
    public record DeleteAccountCommand(GetAccountDto AccountDto) : IRequest;
    public class DeleteAccountHandler : IRequestHandler<DeleteAccountCommand>
    {
        private readonly IDeleteAccountServices _deleteAccountServices;
        public DeleteAccountHandler(IDeleteAccountServices deleteAccountServices)
        {
            _deleteAccountServices = deleteAccountServices;
        }
        public async Task Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
        {
            await _deleteAccountServices.DeleteAccount(request.AccountDto, cancellationToken);
        }
    }
}
