using Accounting.Application.Dtos;
using AccountingDLL.DbEntities;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Infraestructure.EF
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<IdentityUser, UserDto>();
            CreateMap<IdentityUser, AddUserDto>();
            CreateMap<AddUserDto, UserDto>().ReverseMap();
            CreateMap<GoogleUserDto, AddUserDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.email));

            CreateMap<AddUserDto, IdentityUser>();
            CreateMap<IdentityUser, UserDto>();

            CreateMap<Company, CompanyDto>().ReverseMap();
            CreateMap<AddCompanyDto, Company>()
                .ForMember(d => d.start_date, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ReverseMap();

            CreateMap<Branch, BranchDto>().ReverseMap();
            CreateMap<BranchDtoWithoutCompany, Branch>().ReverseMap();

            CreateMap<Account, AccountDto>().ReverseMap()
                  .ForMember(d => d.start_date, opt => opt.MapFrom(src => DateTime.UtcNow));
            CreateMap<AddAccountDto, Account>()
                  .ForMember(d => d.start_date, opt => opt.MapFrom(src => DateTime.UtcNow)).ReverseMap();

            CreateMap<UserRole, UserRoleDto>().ReverseMap();
            CreateMap<UserRole, AddUserDto>().ReverseMap();

            CreateMap<LedgerEntry, LedgerEntryDto>().ReverseMap();

            CreateMap<BalanceSnapshot, GeneralBalanceDto>()
                .ForMember(d => d.branch_name, o => o.MapFrom(s => s.Branch != null ? s.Branch.name : string.Empty))
                .ReverseMap();
            CreateMap<ActualBalance, BalanceDto>().ReverseMap();

            CreateMap<(IdentityUser User, Branch Branch, UserRole Role), UserBranch>()
            .ForMember(d => d.user_id, o => o.MapFrom(s => s.User.Id))
            .ForMember(d => d.branch_id, o => o.MapFrom(s => s.Branch.id))
            .ForMember(d => d.role_id, o => o.MapFrom(s => s.Role.id));

            CreateMap<AddAccountDto, UserRole>()
                .ForMember(dest => dest.role,
                opt => opt.MapFrom(src => src.role_name))
                .ForMember(dest => dest.description,
                opt => opt.MapFrom(src => src.role_description))
                .ForMember(dest => dest.admin,
                opt => opt.MapFrom(src => src.is_admin));


            CreateMap<(Branch branch, IdentityUser user, string description), JournalEntry>()
                .ForMember(d => d.branch_id, o => o.MapFrom(s => s.branch.id))
                .ForMember(d => d.created_by, o => o.MapFrom(s => s.user.Id))
                .ForMember(d => d.description, o => o.MapFrom(s => s.description))
                .ForMember(d => d.date, o => o.MapFrom(s => DateTime.UtcNow));
            CreateMap<(Account account, JournalEntry journalEntry, AddJournalEntryLineDto dto), JournalEntryLine>()
            .ForMember(d => d.account_id,
               o => o.MapFrom(s => s.account.id))
            .ForMember(d => d.journal_entry_id,
               o => o.MapFrom(s => s.journalEntry.id))
            .ForMember(d => d.credit,
             o => o.MapFrom(s => s.dto.credit))
            .ForMember(d => d.debit,
             o => o.MapFrom(s => s.dto.debit));

            CreateMap<(Account account, JournalEntryLine line, AddJournalEntryLineDto dto), LedgerEntry>()
            .ForMember(d => d.account_id,
                o => o.MapFrom(s => s.account.id))
            .ForMember(d => d.journal_entry_line_id,
                o => o.MapFrom(s => s.line.id))
            .ForMember(d => d.entry_date,
                o => o.MapFrom(s => DateTime.UtcNow))
            .ForMember(d => d.running_balance,
                o => o.MapFrom(s => s.dto.credit - s.dto.debit));

            CreateMap<(Branch branch, AddJournalEntryLineDto dto), BalanceSnapshot>()
            .ForMember(d => d.branch_id,
                o => o.MapFrom(s => s.branch.id))
            .ForMember(d => d.date,
                o => o.MapFrom(s => DateTime.UtcNow))
            .ForMember(d => d.total_assets,
                o => o.MapFrom(s => s.dto.credit))
            .ForMember(d => d.total_liabilities,
                o => o.MapFrom(s => s.dto.debit))
            .ForMember(d => d.net_worth,
                o => o.MapFrom(s => s.dto.credit - s.dto.debit));

            CreateMap<(Company company, AddJournalEntryLineDto dto), BalanceSnapshot>()
            .ForMember(d => d.CompanyId,
                o => o.MapFrom(s => s.company.id))
            .ForMember(d => d.date,
                o => o.MapFrom(s => DateTime.UtcNow))
            .ForMember(d => d.total_assets,
                o => o.MapFrom(s => s.dto.credit))
            .ForMember(d => d.total_liabilities,
                o => o.MapFrom(s => s.dto.debit))
            .ForMember(d => d.net_worth,
             o => o.MapFrom(s => s.dto.credit - s.dto.debit));
        }
    }
}
