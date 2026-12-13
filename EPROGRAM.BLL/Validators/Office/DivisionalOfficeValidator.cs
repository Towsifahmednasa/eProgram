// using EPROGRAM.DAO.Entities.Office;
// using EPROGRAM.DAL.Repositories.Office;
// using FluentValidation;

using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAO.Entities.Office;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Office
{
    public class DivisionalOfficeValidator : AbstractValidator<DivisionalOfficeDao>
    {
        private readonly DivisionalOfficeRepository _repo;

        public DivisionalOfficeValidator(DivisionalOfficeRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.DivisionalOfficeName)
                .NotEmpty().WithMessage("Divisional Office Name is required.")
                .MaximumLength(150).WithMessage("Divisional Office Name must be 150 characters or less.");

            RuleFor(x => x.DivisionalOfficeId)
                .GreaterThanOrEqualTo(0).WithMessage("Invalid office id.");

            // Duplicate-name check for both insert & update

            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Divisional Office Name already exists.");
        }

        private bool IsDuplicateName(DivisionalOfficeDao model)
        {
            if (string.IsNullOrWhiteSpace(model.DivisionalOfficeName))
                return false; // NotEmpty will handle this

            int excludeId = model.DivisionalOfficeId;   // 0 for new, >0 for update
            return _repo.IsNameExists(model.DivisionalOfficeName, excludeId);
        }
    }
}
