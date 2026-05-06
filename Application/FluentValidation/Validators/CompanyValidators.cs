using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validators
{
    public class AddCompanyCommandValidator : AbstractValidator<AddCompanyCommand>
    {
        public AddCompanyCommandValidator(IValidator<AddCompanyDto> dtoValidator)
        {
            RuleFor(x => x.CompanyDto)
                .SetValidator(dtoValidator);
        }
    }
    public class GetCompanyQueryValidator : AbstractValidator<GetCompanyQuery>
    {
        public GetCompanyQueryValidator(IValidator<string> stringValidator)
        {
            RuleFor(x => x.CompanyName)
                .SetValidator(stringValidator);
        }
    }
    public class DeleteCompanyCommandValidator : AbstractValidator<DeleteCompanyCommand>
    {
        public DeleteCompanyCommandValidator(IValidator<string> stringValidator)
        {
            RuleFor(x => x.CompanyName)
                .SetValidator(stringValidator);
        }
    }
    public class UpdateCompanyCommandValidator : AbstractValidator<UpdateCompanyCommand>
    {
        public UpdateCompanyCommandValidator(IValidator<UpdateCompanyDto> dtoValidator)
        {
            RuleFor(x => x.CompanyDto)
                .SetValidator(dtoValidator);
        }
    }
}
