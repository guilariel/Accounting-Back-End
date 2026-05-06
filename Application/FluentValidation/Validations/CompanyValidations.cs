using Accounting.Application.Dtos;
using FluentValidation;

namespace Accounting.Application.Validators.Validations
{
    public class AddCompanyDtoValidation : AbstractValidator<AddCompanyDto>
    {
        public AddCompanyDtoValidation()
        {
            RuleFor(x => x.name).NotEmpty().WithMessage("El nombre de la empresa no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la empresa debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la empresa no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la empresa solo puede contener letras, números y espacios.");
        //    RuleFor(x => x.cuit).NotEmpty().WithMessage("El CUIT no puede estar vacío.")
        //        .Matches(@"^\d{2}-\d{8}-\d{1}$").WithMessage("El CUIT debe tener el formato XX-XXXXXXXX-X.");
        }
    }
    public class CompanyDtoValidation : AbstractValidator<CompanyDto>
    {
        public CompanyDtoValidation()
        {
            RuleFor(x => x.name).NotEmpty().WithMessage("El nombre de la empresa no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la empresa debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la empresa no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la empresa solo puede contener letras, números y espacios.");
            //RuleFor(x => x.cuit).NotEmpty().WithMessage("El CUIT no puede estar vacío.")
            //    .Matches(@"^\d{2}-\d{8}-\d{1}$").WithMessage("El CUIT debe tener el formato XX-XXXXXXXX-X.");
            RuleFor(x => x.start_date).NotNull().WithMessage("La fecha de inicio no puede ser nula.")
                .LessThanOrEqualTo(DateTimeOffset.Now).WithMessage("La fecha de inicio no puede ser futura.");
        }
    }
    public class UpdateCompanyDtoValidation : AbstractValidator<UpdateCompanyDto>
    {
        public UpdateCompanyDtoValidation()
        {
            RuleFor(x => x.name).NotEmpty().WithMessage("El nombre de la empresa no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la empresa debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la empresa no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nombre de la empresa solo puede contener letras, números y espacios.");
            RuleFor(x => x.newName).NotEmpty().WithMessage("El nuevo nombre de la empresa no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nuevo nombre de la empresa debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nuevo nombre de la empresa no puede tener más de 100 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El nuevo nombre de la empresa solo puede contener letras, números y espacios.");
            //RuleFor(x => x.cuit).NotEmpty().WithMessage("El CUIT no puede estar vacío.")
            //    .Matches(@"^\d{2}-\d{8}-\d{1}$").WithMessage("El CUIT debe tener el formato XX-XXXXXXXX-X.");
        }
    }
}
