using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services;
using Accounting.Application.Services.AccountServices;
using Accounting.Application.Services.AccountServices.AccountServices;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.UseCases.AccountHandlers
{
    public record AddAccountCommand(AddAccountDto AccountDto) : IRequest;

    public class AddAccountHandler : IRequestHandler<AddAccountCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public readonly IAccountCreationService _accountCreationServices;
        
        public AddAccountHandler(AccountingUnitOfWork accountingUnitOfWork, IAccountCreationService accountCreationServices)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _accountCreationServices = accountCreationServices;
        }
        public async Task Handle(AddAccountCommand request, CancellationToken cancellationToken)
        {
            await using var transaction = await _accountingUnitOfWork.BeginTransactionAsync(cancellationToken);

            await _accountCreationServices.CreateAccount(request.AccountDto, cancellationToken);

            await transaction.CommitAsync(cancellationToken);

        }
    }
}
