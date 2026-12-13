using EPROGRAM.DAO.Entities.CheckList;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.CheckList
{
    public class CheckListSetValidator : AbstractValidator<CheckListSetDao>
    {
        public CheckListSetValidator()
        {
            RuleFor(x => x.SetName)
                .NotEmpty().WithMessage("Checklist Set Name is required.")
                .MaximumLength(200).WithMessage("Checklist Set Name must be 200 characters or less.");

            RuleFor(x => x.Questions)
                .Must(q => q != null && q.Count > 0 && q.Any(z => z.IsActive))
                .WithMessage("Please select at least one active question.");

            // you can add duplicate-name check here later if needed
        }
    }
}
