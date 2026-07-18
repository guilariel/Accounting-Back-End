using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validators
{
    public class AddUserBranchCommandValidator : AbstractValidator<AddUserBranchCommand>
    {
        public AddUserBranchCommandValidator(IValidator<UserBranchDto> dtoValidator)
        {
            RuleFor(x => x.UserBranchDto)
                .SetValidator(dtoValidator);
        }
    }
    public class DeleteUserBranchCommandValidator : AbstractValidator<DeleteUserBranchCommand>
    {
        public DeleteUserBranchCommandValidator(IValidator<GetUserBranchDto> dtoValidator)
        {
            RuleFor(x => x.UserBranchDto)
                .SetValidator(dtoValidator);
        }
    }
     public class GetUserBranchQueryValidator : AbstractValidator<GetUserBranchRoleQuery>
    {
        public GetUserBranchQueryValidator(IValidator<GetUserBranchDto> userBranchDto)
        {
            RuleFor(x => x.UserBranchDto)
                .SetValidator(userBranchDto);
        }
    }
     public class ChangeRoleCommandValidator : AbstractValidator<ChangeRoleCommand>
    {
        public ChangeRoleCommandValidator(IValidator<UserBranchDto> dtoValidator)
        {
            RuleFor(x => x.UserBranchDto)
                .SetValidator(dtoValidator);
        }
    }
    public class AddRoleCommandValidator : AbstractValidator<AddRoleCommand>
    {
        public AddRoleCommandValidator(IValidator<UserRoleDto> dtoValidator)
        {
            RuleFor(x => x.UserRoleDto)
                .SetValidator(dtoValidator);
        }
    }
}
