using System.Collections.Generic;
using System.Linq;
using EPROGRAM.DAO.Entities.CheckList;
using EPROGRAM.DAL.Repositories.CheckList;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.CheckList
{
    public class CheckListQuestionBankValidator : AbstractValidator<CheckListQuestionBankDao>
    {
        private readonly CheckListQuestionBankRepository _repo;

        private static readonly HashSet<string> AllowedAnswerTypes =
            new HashSet<string>(new[]
            {
                "TextBox",
                "TextArea",
                "RadioButton",
                "CheckBox",
                "Dropdown",
                "Rating",
                "Date",
                "Time",
                "Int",
                "File"
            });

        private static readonly HashSet<string> OptionBasedTypes =
            new HashSet<string>(new[]
            {
                "RadioButton",
                "CheckBox",
                "Dropdown"
            });

        public CheckListQuestionBankValidator(CheckListQuestionBankRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.QuestionTitle)
                .NotEmpty().WithMessage("Question Title is required.")
                .MaximumLength(500).WithMessage("Question Title must be 500 characters or less.");

            RuleFor(x => x.QuestionDescription)
                .MaximumLength(1000).WithMessage("Question Description must be 1000 characters or less.");

            RuleFor(x => x.AnswerGroupType)
                .NotEmpty().WithMessage("Answer Group Type is required.")
                .Must(type => AllowedAnswerTypes.Contains(type))
                .WithMessage("Answer Group Type is invalid.");

            RuleFor(x => x)
                .Must(x => !x.IsSignboard || string.Equals(x.AnswerGroupType, "RadioButton"))
                .WithMessage("Signboard question হলে Answer Group Type অবশ্যই RadioButton হতে হবে.");

            // ✅ Options required only for option-based types
            When(x => IsOptionBased(x.AnswerGroupType), () =>
            {
                RuleFor(x => x.Options)
                    .NotNull()
                    .Must(list => list != null && list.Any(o => !string.IsNullOrWhiteSpace(o.OptionText)))
                    .WithMessage("Options are required for RadioButton / CheckBox / Dropdown.");

                RuleForEach(x => x.Options)
                    .SetValidator(new CheckListQuestionBankOptionValidator());
            });

            // 🔁 Duplicate title check (full unique)
            RuleFor(x => x)
                .Must(model => !IsDuplicateTitle(model))
                .WithMessage("Another question already exists with the same title.");
        }

        private static bool IsOptionBased(string? type)
        {
            if (string.IsNullOrWhiteSpace(type)) return false;
            return OptionBasedTypes.Contains(type.Trim());
        }

        private bool IsDuplicateTitle(CheckListQuestionBankDao model)
        {
            if (string.IsNullOrWhiteSpace(model.QuestionTitle))
                return false;

            int excludeId = model.QuestionId;
            return _repo.IsTitleExists(model.QuestionTitle, excludeId);
        }
    }
}
