using Accounting.Application.Dtos;
using Accounting.Application.UseCases.AccountHandlers;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validators
{
    public class AddAccountCommandValidator : AbstractValidator<AddAccountCommand>
    {
        public AddAccountCommandValidator(IValidator<AddAccountDto> dtoValidator)
        {
            RuleFor(x => x.AccountDto)
                .SetValidator(dtoValidator);
        }
    }
    public class GetAccountQueryValidator : AbstractValidator<GetAccountQuery>
    {
        public GetAccountQueryValidator(IValidator<GetAccountDto> dtoValidator)
        {
            RuleFor(x => x.GetAccountDto)
                .SetValidator(dtoValidator);
        }
    }
    public class GetCompanyAccountsQueryValidator : AbstractValidator<GetCompanyAccountsQuery>
    {
        public GetCompanyAccountsQueryValidator(IValidator<string> stringValidator)
        {
            RuleFor(x => x.CompanyName)
                .SetValidator(stringValidator);
        }
    }
    public class DeleteAccountCommandValidator : AbstractValidator<DeleteAccountCommand>
    {
        public DeleteAccountCommandValidator(IValidator<GetAccountDto> stringValidator)
        {
            RuleFor(x => x.AccountDto)
                .SetValidator(stringValidator);
        }
    }
     public class UpdateAccountCommandValidator : AbstractValidator<UpdateAccountCommand>
    {
        public UpdateAccountCommandValidator(IValidator<UpdateAccountDto> dtoValidator)
        {
            RuleFor(x => x.AccountDto)
                .SetValidator(dtoValidator);
        }
    }
    public class GetEntryLinesByAccountQueryValidator : AbstractValidator<GetEntryLinesByAccountQuery>
    {
        public GetEntryLinesByAccountQueryValidator(IValidator<GetAccountDto> dtoValidator)
        {
            RuleFor(x => x.AccountDto)
                .SetValidator(dtoValidator);
        }
    }
    public class ChangeFundsAccountCommandValidator : AbstractValidator<ChangeFundsAccountCommand>
    {
        public ChangeFundsAccountCommandValidator(IValidator<AddJournalEntryLineDto> dtoValidator)
        {
            RuleFor(x => x.JournalEntryLineDto)
                .SetValidator(dtoValidator);
        }
    }
    public class GetAccountBalanceQueryValidator : AbstractValidator<GetAccountBalanceQuery>
    {
        public GetAccountBalanceQueryValidator(IValidator<GetAccountDto> dtoValidator)
        {
            RuleFor(x => x.AccountDto)
                .SetValidator(dtoValidator);
        }
    }
    public class GetJournalEntriesByAccountQueryValidator : AbstractValidator<GetEntryLinesByAccountQuery>
    {
        public GetJournalEntriesByAccountQueryValidator(IValidator<GetAccountDto> dtoValidator)
        {
            RuleFor(x => x.AccountDto)
                .SetValidator(dtoValidator);
        }
    }
}
