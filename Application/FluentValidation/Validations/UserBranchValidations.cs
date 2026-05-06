using Accounting.Application.Dtos;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validations
{
    public class UserBranchValidations : AbstractValidator<UserBranchDto>
    {
        public UserBranchValidations() 
        {
            RuleFor(x => x.user_name).NotEmpty().WithMessage("El nombre de usuario no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de usuario debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de usuario no puede tener más de 100 caracteres.");
            RuleFor(x => x.branch_name).NotEmpty().WithMessage("El nombre de la sucursal no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la sucursal debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la sucursal no puede tener más de 100 caracteres.");
            RuleFor(x => x.role_name).NotEmpty().WithMessage("El nombre del rol no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre del rol debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre del rol no puede tener más de 100 caracteres.");
        }
    }
    public class GetUserBranchValidations : AbstractValidator<GetUserBranchDto>
    {
        public GetUserBranchValidations()
        {
            RuleFor(x => x.user_name).NotEmpty().WithMessage("El nombre de usuario no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de usuario debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de usuario no puede tener más de 100 caracteres.");
            RuleFor(x => x.branch_name).NotEmpty().WithMessage("El nombre de la sucursal no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la sucursal debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la sucursal no puede tener más de 100 caracteres.");
        }
    }
}
