using Accounting.Application.Dtos;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validations
{
    public class LedgerValidations
    {
        public class GetLedgerDtoValidator : AbstractValidator<GetLedgerDto>
        {
            public GetLedgerDtoValidator()
            {
                RuleFor(x => x.account_name).NotEmpty().WithMessage("El nombre de la cuenta no puede estar vacío.")
                    .MinimumLength(3).WithMessage("El nombre de la cuenta debe tener al menos 3 caracteres.")
                    .MaximumLength(100).WithMessage("El nombre de la cuenta no puede tener más de 100 caracteres.")
                    .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la cuenta solo puede contener letras, números y espacios.");
                RuleFor(x => x.branch_name).NotEmpty().WithMessage("El nombre de la sucursal no puede estar vacío.")
                    .MinimumLength(3).WithMessage("El nombre de la sucursal debe tener al menos 3 caracteres.")
                    .MaximumLength(100).WithMessage("El nombre de la sucursal no puede tener más de 100 caracteres.")
                    .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la sucursal solo puede contener letras, números y espacios.");
                RuleFor(x => x.created_by).NotEmpty().WithMessage("El nombre del creador no puede estar vacío.")
                    .MinimumLength(3).WithMessage("El nombre del creador debe tener al menos 3 caracteres.")
                    .MaximumLength(100).WithMessage("El nombre del creador no puede tener más de 100 caracteres.")
                    .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre del creador solo puede contener letras, números y espacios.");
            }
        }
        public class GetLedgerByTimeValidator : AbstractValidator<GetLedgerByTime>
        {
            public GetLedgerByTimeValidator()
            {
                RuleFor(x => x.account_name).NotEmpty().WithMessage("El nombre de la cuenta no puede estar vacío.")
                    .MinimumLength(3).WithMessage("El nombre de la cuenta debe tener al menos 3 caracteres.")
                    .MaximumLength(100).WithMessage("El nombre de la cuenta no puede tener más de 100 caracteres.")
                    .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la cuenta solo puede contener letras, números y espacios.");
                RuleFor(x => x.entry_date).NotEmpty().WithMessage("La fecha de la entrada no puede estar vacía.")
                    .LessThanOrEqualTo(DateTime.Now).WithMessage("La fecha de la entrada no puede ser futura.");
            }
        }
    }
}