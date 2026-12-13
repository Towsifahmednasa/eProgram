using EPROGRAM.DAO.Entities.CheckList;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.CheckList
{
    public class CheckListQuestionBankOptionValidator : AbstractValidator<CheckListQuestionBankOptionDao>
    {
        public CheckListQuestionBankOptionValidator()
        {
            
            When(o => !string.IsNullOrWhiteSpace(o.OptionText), () =>
            {
                RuleFor(o => o.OptionText)
                    .MaximumLength(500)
                    .WithMessage("Option Text must be 500 characters or less.");

                RuleFor(o => o.SortOrder)
                    .GreaterThanOrEqualTo(0)
                    .When(o => o.SortOrder.HasValue)
                    .WithMessage("Sort Order must be greater than or equal to 0.");
            });

            // NOTE: We are not forcing OptionText to be required here,
            // because at list level we will check:
            // "at least one option with text".
        }
    }
}
