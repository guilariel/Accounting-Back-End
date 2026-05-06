using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validators
{
    public class AddUserCommandValidator : AbstractValidator<AddUserCommand>
    {
        public AddUserCommandValidator(IValidator<AddUserDto> dtoValidator)
        {
            RuleFor(x => x.UserDto)
                .SetValidator(dtoValidator);
        }
    }

    public class GetUserByEmailQueryValidator : AbstractValidator<GetUserByEmailQuery>
    {
        public GetUserByEmailQueryValidator(IValidator<string> stringValidator)
        {
            RuleFor(x => x.Email)
                .SetValidator(stringValidator);
        }
    }
    public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
    {
        public DeleteUserCommandValidator(IValidator<string> stringValidator)
        {
            RuleFor(x => x.Email)
                .SetValidator(stringValidator);
        }
    }
}
