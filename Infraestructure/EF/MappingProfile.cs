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

            CreateMap<Account, AccountDto>().ReverseMap()
                  .ForMember(d => d.start_date, opt => opt.MapFrom(src => DateTime.UtcNow));
            CreateMap<AddAccountDto, Account>()
                  .ForMember(d => d.start_date, opt => opt.MapFrom(src => DateTime.UtcNow)).ReverseMap();

            CreateMap<UserRole, UserRoleDto>().ReverseMap();
            CreateMap<UserRole, AddUserDto>().ReverseMap();

            CreateMap<LedgerEntry, LedgerEntryDto>().ReverseMap();

            CreateMap<BalanceSnapshot, GeneralBalanceDto>().ReverseMap();
        }
    }
}
