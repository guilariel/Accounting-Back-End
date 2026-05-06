using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validators
{
    public class GetGeneralBalanceQueryValidator : AbstractValidator<GetGeneralBalaneBranchQuery>
    {
        public GetGeneralBalanceQueryValidator(IValidator<GetGeneralBalanceBranchDto> dtoValidator)
        {
            RuleFor(x => x.GetGeneralBalanceDto)
                .SetValidator(dtoValidator);
        }
    }
    public class GetGeneralBalanceCompanyQueryValidator : AbstractValidator<GetGeneralBalanceCompanyQuery>
    {
        public GetGeneralBalanceCompanyQueryValidator(IValidator<GetGeneralBalanceCompanyDto> dtoValidator)
        {
            RuleFor(x => x.GetGeneralBalanceDto)
                .SetValidator(dtoValidator);
        }
    }
}
