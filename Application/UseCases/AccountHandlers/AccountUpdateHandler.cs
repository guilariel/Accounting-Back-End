using Accounting.Application.Dtos;
using Accounting.Application.Services.AccountServices;
using Accounting.Application.Services.BranchServices;
using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using MediatR;

namespace Accounting.Application.UseCases.AccountHandlers
{
    public record UpdateAccountCommand(UpdateAccountDto AccountDto) : IRequest;
    public class UpdateAccountHandler : IRequestHandler<UpdateAccountCommand>
    {
        private readonly IUpdateAccountService _updateAccountService;
        public UpdateAccountHandler(IUpdateAccountService updateAccountService)
        {
            _updateAccountService = updateAccountService;
        }
        public async Task Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            await _updateAccountService.UpdateAccount(request.AccountDto, cancellationToken); 
        }
    }
}
