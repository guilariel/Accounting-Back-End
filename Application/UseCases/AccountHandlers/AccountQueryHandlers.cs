using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Application.Services;
using Accounting.Application.Services.AccountServices;
using Accounting.Infraestructure.EF;
using AccountingDLL.DbEntities;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.UseCases.AccountHandlers
{
    public record GetAccountQuery(GetAccountDto GetAccountDto) : IRequest<AccountDto>;

    public class GetAccountHandler : IRequestHandler<GetAccountQuery, AccountDto>
    {
        private readonly IAccountQueryServices _accountQueryServices;
        public GetAccountHandler(IAccountQueryServices accountQueryServices)
        {
            _accountQueryServices = accountQueryServices;
        }
        public async Task<AccountDto> Handle(GetAccountQuery request, CancellationToken cancellationToken)
        {
            return await _accountQueryServices.GetAccountDto(request.GetAccountDto, cancellationToken);
        }
    }
    public record GetCompanyAccountsQuery(string CompanyName) : IRequest<List<AccountDto>>;

    public class GetCompanyAccountsHandler : IRequestHandler<GetCompanyAccountsQuery, List<AccountDto>>
    {
        private readonly IAccountQueryServices _accountQueryServices;
        public GetCompanyAccountsHandler(IAccountQueryServices accountQueryServices)
        {
            _accountQueryServices = accountQueryServices;
        }
        public async Task<List<AccountDto>> Handle(GetCompanyAccountsQuery request, CancellationToken cancellationToken)
        {
            return await _accountQueryServices.GetCompanyAccounts(request.CompanyName, cancellationToken);
        }
    }

    public record GetAccountsByUserAndBranchesQuery(GetAllAccountsByUserAndBranchesDto UserAndBranchesDto) : IRequest<List<AccountDto>>;
    public class GetAccountsByUserAndBranchesHandler : IRequestHandler<GetAccountsByUserAndBranchesQuery, List<AccountDto>>
    {
        private readonly IAccountQueryServices _accountQueryServices;
        public GetAccountsByUserAndBranchesHandler(IAccountQueryServices accountQueryServices)
        {
            _accountQueryServices = accountQueryServices;
        }
        public async Task<List<AccountDto>> Handle(GetAccountsByUserAndBranchesQuery request, CancellationToken cancellationToken)
        {
            return await _accountQueryServices.GetAccountsByUserAndBranches(request.UserAndBranchesDto, cancellationToken);
        }
    }
}
