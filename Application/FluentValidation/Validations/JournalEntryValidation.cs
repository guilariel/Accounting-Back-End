using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validations
{
    public class AddJournalEntryDtoValidation : AbstractValidator<AddJournalEntryLineDto>
    {
        public AddJournalEntryDtoValidation()
        {
            RuleFor(x => x.branch_name).NotEmpty().WithMessage("El nombre de la empresa no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de la empresa debe tener al menos 3 caracteres.")
                .MaximumLength(100).WithMessage("El nombre de la empresa no puede tener más de 100 caracteres.");
            RuleFor(x => x.description).NotEmpty().WithMessage("La descripción no puede estar vacía.")
                .MinimumLength(5).WithMessage("La descripción debe tener al menos 5 caracteres.")
                .MaximumLength(500).WithMessage("La descripción no puede tener más de 500 caracteres.");
        }
    }
}
