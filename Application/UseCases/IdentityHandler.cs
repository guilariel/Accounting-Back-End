using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Infraestructure.EF;
using AccountingDLL;
using AccountingDLL.DbEntities;
using AccountingDLL.Repositories;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.UseCases
{
    public record AddUserCommand(AddUserDto UserDto) : IRequest<UserDto>;
    public class AddUserHandler : IRequestHandler<AddUserCommand, UserDto>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public readonly UserManager<IdentityUser> _userManager;
        public readonly IMapper _mapper;
        public AddUserHandler(AccountingUnitOfWork accountingUnitOfWork, UserManager<IdentityUser> userManager, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task<UserDto> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            IdentityUser user = _mapper.Map<IdentityUser>(request.UserDto);
            var result = await _userManager.CreateAsync(user);

            return _mapper.Map<UserDto>(user);
        }
    }

    public record GetUserByEmailQuery(string Email) : IRequest<UserDto>;

    public class GetUserByEmailHandler : IRequestHandler<GetUserByEmailQuery, UserDto>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public readonly UserManager<IdentityUser> _userManager;
        public readonly IMapper _mapper;
        public GetUserByEmailHandler(AccountingUnitOfWork accountingUnitOfWork,UserManager<IdentityUser> userManager,IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task<UserDto> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
        {
            IdentityUser? user = await _userManager.FindByEmailAsync(request.Email).GetOrThrowAsync("User not found");
            List<int> branchId = await _accountingUnitOfWork.UserBranchRepository.GetBranchesIdsByUserIdAsync(user.Id, cancellationToken);
            List<Branch> branch = await _accountingUnitOfWork.BranchRepository.GetAllByIds(branchId, cancellationToken);
            List<BranchDto> branchDto = _mapper.Map<List<BranchDto>>(branch);
            return _mapper.Map<UserDto>(user, opt => opt.AfterMap((src, dest) => dest.branches = branchDto));
        }
    }


    public record DeleteUserCommand(string Email) : IRequest;

    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public readonly UserManager<IdentityUser> _userManager;
        public readonly IMapper _mapper;
        public DeleteUserHandler(AccountingUnitOfWork accountingUnitOfWork, UserManager<IdentityUser> userManager, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            IdentityUser? user = await _userManager.FindByEmailAsync(request.Email).GetOrThrowAsync("User not found");
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                throw new Exception("Could not delete user");
        }
    }
}