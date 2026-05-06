using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using FluentValidation;

namespace Accounting.Application.FluentValidation.Validators
{
    public class AddBranchCommandValidator : AbstractValidator<AddBranchCommand>
    {
        public AddBranchCommandValidator(IValidator<BranchDto> dtoValidator)
        {
            RuleFor(x => x.branchDto)
                .SetValidator(dtoValidator);
        }
    }
    public class GetBranchQueryValidator : AbstractValidator<GetBranchQuery>
    {
        public GetBranchQueryValidator(IValidator<string> stringValidator)
        {
            RuleFor(x => x.BranchName)
                .SetValidator(stringValidator);
        }
    }
    public class DeleteBranchCommandValidator : AbstractValidator<DeleteBranchCommand>
    {
        public DeleteBranchCommandValidator(IValidator<string> stringValidator)
        {
            RuleFor(x => x.BranchName)
                .SetValidator(stringValidator);
        }
    }
    public class UpdateBranchCommandValidator : AbstractValidator<UpdateBranchCommand>
    {
        public UpdateBranchCommandValidator(IValidator<UpdateBranchDto> dtoValidator)
        {
            RuleFor(x => x.branchDto)
                .SetValidator(dtoValidator);
        }
    }
}
