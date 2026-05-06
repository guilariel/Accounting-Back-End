using Accounting.Application.Dtos;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validations
{
    public class BalanceValidations
    {
        public class GetGeneralBalanceDtoValidator : AbstractValidator<GetGeneralBalanceBranchDto>
        {
            public GetGeneralBalanceDtoValidator()
            {
                RuleFor(x => x.branch_name).NotEmpty().WithMessage("El nombre de la sucursal no puede estar vacío.")
                    .MinimumLength(3).WithMessage("El nombre de la sucursal debe tener al menos 3 caracteres.")
                    .MaximumLength(100).WithMessage("El nombre de la sucursal no puede tener más de 100 caracteres.")
                    .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la sucursal solo puede contener letras, números y espacios.");
            }
        }
        public class GetGeneralBalanceCompanyDtoValidator : AbstractValidator<GetGeneralBalanceCompanyDto>
        {
            public GetGeneralBalanceCompanyDtoValidator()
            {
                RuleFor(x => x.company_name).NotEmpty().WithMessage("El nombre de la empresa no puede estar vacío.")
                    .MinimumLength(3).WithMessage("El nombre de la empresa debe tener al menos 3 caracteres.")
                    .MaximumLength(100).WithMessage("El nombre de la empresa no puede tener más de 100 caracteres.")
                    .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la empresa solo puede contener letras, números y espacios.");
            }
        }
    }
}
