using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validators
{
    public class GetLedgerQueryValidator : AbstractValidator<GetLedgerQuery>
    {
        public GetLedgerQueryValidator(IValidator<GetLedgerDto> validator) 
        {
            RuleFor(x => x.LedgerDto)
            .SetValidator(validator);
        }
    }
    public class GetLedgerByTimeQueryValidator : AbstractValidator<GetLedgerByDateQuery>
    {
        public GetLedgerByTimeQueryValidator(IValidator<GetLedgerByTime> validator)
        {
            RuleFor(x => x.getLedgerByDate)
            .SetValidator(validator);
        }
    }
}
