using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services.LedgerServices;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Query;

namespace Accounting.Application.UseCases
{
    public record GetLedgerQuery(GetLedgerDto LedgerDto) : IRequest<LedgerEntryDto>;
    public class GetLedgerHandler : IRequestHandler<GetLedgerQuery, LedgerEntryDto>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public readonly UserManager<IdentityUser> _userManager;
        public readonly IMapper _mapper;
        public readonly GetServices _getServices;
        public readonly MapLedgerServices _ledgerServices;
        public GetLedgerHandler(AccountingUnitOfWork accountingUnitOfWork, UserManager<IdentityUser> userManager, IMapper mapper, GetServices getServices, MapLedgerServices ledgerServices)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _userManager = userManager;
            _mapper = mapper;
            _getServices = getServices;
            _ledgerServices = ledgerServices;
        }
        public async Task<LedgerEntryDto> Handle(GetLedgerQuery request, CancellationToken cancellationToken)
        {
            Branch branch = await _getServices.GetBranch(request.LedgerDto.branch_name, cancellationToken);
            Account account = await _getServices.GetAccount(request.LedgerDto.account_name, cancellationToken);
            IdentityUser user = await _userManager.FindByNameAsync(request.LedgerDto.created_by).GetOrThrowAsync("User not found");
            LedgerEntry ledgerEntry = await _getServices.GetLedgerByAccount(account.id, cancellationToken);
            JournalEntryLine journalEntryLine = await _getServices.GetJournalEntryLineById(ledgerEntry.journal_entry_line_id, cancellationToken);
            JournalEntry journalEntry = await _getServices.GetJournalEntry(journalEntryLine.journal_entry_id, cancellationToken);

            LedgerEntryDto ledgerEntryDto = await _ledgerServices.MapLedgerEntryDto(ledgerEntry, account, branch, user, journalEntry);
            return ledgerEntryDto;
        }
    }

    public record GetLedgerByDateQuery(GetLedgerByTime getLedgerByDate) : IRequest<LedgerEntryDto>;
    public class GetLedgerByDateHandler : IRequestHandler<GetLedgerByDateQuery, LedgerEntryDto>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public readonly UserManager<IdentityUser> _userManager;
        public readonly IMapper _mapper;
        public readonly GetServices _getServices;
        public readonly MapLedgerServices _ledgerServices;

        public GetLedgerByDateHandler(AccountingUnitOfWork accountingUnitOfWork, UserManager<IdentityUser> userManager, IMapper mapper, GetServices getServices, MapLedgerServices ledgerServices)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _userManager = userManager;
            _mapper = mapper;
            _getServices = getServices;
            _ledgerServices = ledgerServices;
        }
        public async Task<LedgerEntryDto> Handle(GetLedgerByDateQuery request, CancellationToken cancellationToken)
        {
            Account account = await _getServices.GetAccount(request.getLedgerByDate.account_name, cancellationToken);
            Branch branch = await _getServices.GetBranch(account.branch_id, cancellationToken);
            LedgerEntry ledgerEntry = await _getServices.GetLedgerByAccountAndDate(account.id, request.getLedgerByDate.entry_date, cancellationToken);
            JournalEntryLine journalEntryLine = await _getServices.GetJournalEntryLineById(ledgerEntry.journal_entry_line_id, cancellationToken);
            JournalEntry journalEntry = await _getServices.GetJournalEntry(journalEntryLine.journal_entry_id, cancellationToken);
            IdentityUser user = await _userManager.FindByIdAsync(journalEntry.created_by).GetOrThrowAsync("User not found");

            LedgerEntryDto ledgerEntryDto = await _ledgerServices.MapLedgerEntryDto(ledgerEntry, account, branch, user, journalEntry);
            return ledgerEntryDto;
        }
    }


}