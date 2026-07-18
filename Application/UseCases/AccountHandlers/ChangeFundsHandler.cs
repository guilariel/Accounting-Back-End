using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services;
using Accounting.Application.Services.AccountServices;
using Accounting.Application.Services.BalanceServices;
using Accounting.Application.Services.BranchServices;
using Accounting.Application.Services.JournalEntryServices;
using Accounting.Domain;
using Accounting.Infraestructure.EF;
using AccountingDLL;
using AccountingDLL.DbEntities;
using AccountingDLL.Repositories;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace Accounting.Application.UseCases.AccountHandlers
{
    public record ChangeFundsAccountCommand(AddJournalEntryLineDto JournalEntryLineDto) : IRequest;
    public class ChangeFundsAccountHandler : IRequestHandler<ChangeFundsAccountCommand>
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IManageFundsService _manageFundsService;
        public ChangeFundsAccountHandler(AccountingUnitOfWork accountingUnitOfWork, IManageFundsService manageFundsService)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _manageFundsService = manageFundsService;
        }
        public async Task Handle(ChangeFundsAccountCommand request, CancellationToken cancellationToken)
        {
            await using var transaction = await _accountingUnitOfWork.BeginTransactionAsync(cancellationToken);

            await _manageFundsService.ChangeFundsService(request.JournalEntryLineDto, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
    }
}