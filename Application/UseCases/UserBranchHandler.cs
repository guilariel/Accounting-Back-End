using Accounting;
using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Infraestructure;
using Accounting.Infraestructure.EF;
using AccountingDLL;
using AccountingDLL.DbEntities;
using AccountingDLL.Repositories;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.UseCases
{
    public record AddUserBranchCommand(UserBranchDto UserBranchDto) : IRequest;
    public class AddUserBranchHandler : IRequestHandler<AddUserBranchCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public readonly UserManager<IdentityUser> _userManager;
        public readonly IMapper _mapper;
        public AddUserBranchHandler(AccountingUnitOfWork accountingUnitOfWork, UserManager<IdentityUser> userManager, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task Handle(AddUserBranchCommand request, CancellationToken cancellationToken)
        {
            IdentityUser user = await _userManager.FindByNameAsync(request.UserBranchDto.user_name).GetOrThrowAsync("User not found");
            Branch branch = await _accountingUnitOfWork.BranchRepository.GetByNameAsync(request.UserBranchDto.branch_name).GetOrThrowAsync("Branch not found");
            UserRole userRole = await _accountingUnitOfWork.UserRolesRepository.GetUserRoleByNameAsync(request.UserBranchDto.role_name).GetOrThrowAsync("Role not found");

            UserBranch userBranch = new UserBranch
            {
                user_id = user.Id,
                branch_id = branch.id,
                role_id = userRole.id,
            };

            await _accountingUnitOfWork.UserBranchRepository.AddAsync(userBranch);
        }
    }
    public record DeleteUserBranchCommand(GetUserBranchDto UserBranchDto) : IRequest;

    public class DeleteUserBranchHandler : IRequestHandler<DeleteUserBranchCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public readonly UserManager<IdentityUser> _userManager;
        public readonly IMapper _mapper;
        public DeleteUserBranchHandler(AccountingUnitOfWork accountingUnitOfWork, UserManager<IdentityUser> userManager, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task Handle(DeleteUserBranchCommand request, CancellationToken cancellationToken)
        {
            IdentityUser user = await _userManager.FindByNameAsync(request.UserBranchDto.user_name).GetOrThrowAsync("User not found");
            Branch branch = await _accountingUnitOfWork.BranchRepository.GetByNameAsync(request.UserBranchDto.branch_name).GetOrThrowAsync("Branch not found");
            UserBranch userBranch = await _accountingUnitOfWork.UserBranchRepository.GetByIdAsync(user.Id, branch.id).GetOrThrowAsync("User or Branch not founded");

            await _accountingUnitOfWork.UserBranchRepository.DeleteAsync(userBranch);
        }
    }
    public record GetUserBranchQuery(string UserName) : IRequest<List<BranchDto>>;
    public class GetUserBranchHandler : IRequestHandler<GetUserBranchQuery, List<BranchDto>>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public readonly UserManager<IdentityUser> _userManager;
        public readonly IMapper _mapper;
        public GetUserBranchHandler(AccountingUnitOfWork accountingUnitOfWork, UserManager<IdentityUser> userManager, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task<List<BranchDto>> Handle(GetUserBranchQuery request, CancellationToken cancellationToken)
        {
            IdentityUser user = await _userManager.FindByNameAsync(request.UserName).GetOrThrowAsync("User not found");
            List<int> branchIds = await _accountingUnitOfWork.UserBranchRepository.GetBranchesIdsByUserIdAsync(user.Id);
            List<Branch> branches = await _accountingUnitOfWork.BranchRepository.GetAllByIds(branchIds);
            List<BranchDto> branchesDto = _mapper.Map<List<BranchDto>>(branches);
            List<Company> companies = await _accountingUnitOfWork.CompanyRepository.GetByCompanyIdsOfBranches(branches);
            for (int i = 0; i < branchesDto.Count; i++)
            {
                BranchDto branchDto = branchesDto[i];
                Company company = companies[i];
                if (company != null)
                {
                    branchDto.companyName = company.name;
                }
            }
            return branchesDto;
        }
    }
    public record ChangeRoleCommand(UserBranchDto UserBranchDto) : IRequest;

    public class ChangeRoleHandler : IRequestHandler<ChangeRoleCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public readonly UserManager<IdentityUser> _userManager;
        public readonly IMapper _mapper;
        public ChangeRoleHandler(AccountingUnitOfWork accountingUnitOfWork, UserManager<IdentityUser> userManager, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task Handle(ChangeRoleCommand request, CancellationToken cancellationToken)
        {
            IdentityUser user = await _userManager.FindByNameAsync(request.UserBranchDto.user_name).GetOrThrowAsync("User not found");
            UserRole userRole = await _accountingUnitOfWork.UserRolesRepository.GetUserRoleByNameAsync(request.UserBranchDto.role_name).GetOrThrowAsync("Role not found");
            userRole.role = request.UserBranchDto.role_name;
            await _accountingUnitOfWork.UserRolesRepository.UpdateAsync(userRole);
        }
    }
    public record AddRoleCommand(UserRoleDto UserRoleDto) : IRequest;
    public class AddRoleHandler : IRequestHandler<AddRoleCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public readonly UserManager<IdentityUser> _userManager;
        public readonly IMapper _mapper;
        public AddRoleHandler(AccountingUnitOfWork accountingUnitOfWork, UserManager<IdentityUser> userManager, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task Handle(AddRoleCommand request, CancellationToken cancellationToken)
        {
            UserRole userRole = _mapper.Map<UserRole>(request.UserRoleDto);
            await _accountingUnitOfWork.UserRolesRepository.AddAsync(userRole);
        }
    }
}