using Accounting.Application.Dtos;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validations
{
    public class AccountDtoValidations : AbstractValidator<AccountDto>
    {
        public AccountDtoValidations()
        {
            RuleFor(x => x.name).NotEmpty().WithMessage("El nombre de la cuenta no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la cuenta debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la cuenta no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la cuenta solo puede contener letras, números y espacios.");
            RuleFor(x => x.nature).NotEmpty().WithMessage("La naturaleza de la cuenta no puede estar vacía.")
                .Must(nature => nature == "Debit" || nature == "Credit")
                .WithMessage("La naturaleza de la cuenta debe ser 'Debit' o 'Credit'.");
            RuleFor(x => x.branch_name).NotEmpty().WithMessage("El nombre de la sucursal no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la sucursal debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la sucursal no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la sucursal solo puede contener letras, números y espacios.");
        }
    }
    public class GetAccountDtoValidations : AbstractValidator<GetAccountDto>
    {
        public GetAccountDtoValidations()
        {
            RuleFor(x => x.name).NotEmpty().WithMessage("El nombre de la cuenta no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la cuenta debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la cuenta no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la cuenta solo puede contener letras, números y espacios.");
            RuleFor(x => x.branch_name).NotEmpty().WithMessage("El nombre de la sucursal no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la sucursal debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la sucursal no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la sucursal solo puede contener letras, números y espacios.");
        }
    }
    public class AddAccountDtoValidations : AbstractValidator<AddAccountDto>
    {
        public AddAccountDtoValidations()
        {
            RuleFor(x => x.name).NotEmpty().WithMessage("El nombre de la cuenta no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la cuenta debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la cuenta no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la cuenta solo puede contener letras, números y espacios.");
            RuleFor(x => x.type).NotEmpty().WithMessage("El tipo de la cuenta no puede estar vacío.");
            RuleFor(x => x.nature).NotEmpty().WithMessage("La naturaleza de la cuenta no puede estar vacía.");
            RuleFor(x => x.start_date).NotEmpty().WithMessage("La fecha de inicio de la cuenta no puede estar vacía.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("La fecha de inicio de la cuenta no puede ser una fecha futura.");
            RuleFor(x => x.branch_name).NotEmpty().WithMessage("El nombre de la sucursal no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la sucursal debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la sucursal no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la sucursal solo puede contener letras, números y espacios.");
        }
    } 
    public class UpdateAccountDtoValidations : AbstractValidator<UpdateAccountDto>
    {
        public UpdateAccountDtoValidations()
        {
            RuleFor(x => x.name).NotEmpty().WithMessage("El nombre de la cuenta no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la cuenta debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la cuenta no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la cuenta solo puede contener letras, números y espacios.");
            RuleFor(x => x.type).NotEmpty().WithMessage("El tipo de la cuenta no puede estar vacío.");
            RuleFor(x => x.nature).NotEmpty().WithMessage("La naturaleza de la cuenta no puede estar vacía.");
            RuleFor(x => x.branch_name).NotEmpty().WithMessage("El nombre de la sucursal no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la sucursal debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la sucursal no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la sucursal solo puede contener letras, números y espacios.");
        }
    }
    }