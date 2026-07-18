using Accounting.Application.Dtos;
using AccountingDLL.DbEntities;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.Services.LedgerServices
{
    public interface IMapLedgerServices
    {
        Task<LedgerEntryDto> MapLedgerEntryDto(LedgerEntry ledgerEntry, Account account, Branch branch, IdentityUser user, JournalEntry journalEntry);
    }
    public class MapLedgerServices : IMapLedgerServices
    {
        private readonly IMapper _mapper;
        public MapLedgerServices(IMapper mapper)
        {
            _mapper = mapper;
        }
        public async Task<LedgerEntryDto> MapLedgerEntryDto(LedgerEntry ledgerEntry, Account account, Branch branch, IdentityUser user, JournalEntry journalEntry)
        {
            LedgerEntryDto ledgerEntryDto = _mapper.Map<LedgerEntryDto>(ledgerEntry);
            ledgerEntryDto.account_name = account.name;
            ledgerEntryDto.branch_name = branch.name;
            ledgerEntryDto.created_by = user.UserName;
            ledgerEntryDto.description = journalEntry.description;
            return ledgerEntryDto;
        }
    }
}
