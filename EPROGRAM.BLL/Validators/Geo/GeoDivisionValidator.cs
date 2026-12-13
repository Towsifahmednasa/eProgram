using EPROGRAM.DAL.Repositories.Geo;
using EPROGRAM.DAO.Entities.Geo;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Geo
{
    public class GeoDivisionValidator : AbstractValidator<GeoDivisionDao>
    {
        private readonly GeoDivisionRepository _repo;

        public GeoDivisionValidator(GeoDivisionRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.DivisionName)
                .NotEmpty().WithMessage("Division Name is required.")
                .MaximumLength(150).WithMessage("Division Name must be 150 characters or less.");

            RuleFor(x => x.DivisionId)
                .GreaterThanOrEqualTo(0).WithMessage("Invalid division id.");

            // Duplicate-name check for both insert & update
            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Division Name already exists.");
        }

        private bool IsDuplicateName(GeoDivisionDao model)
        {
            if (string.IsNullOrWhiteSpace(model.DivisionName))
                return false; // NotEmpty will handle this

            int excludeId = model.DivisionId;   // 0 for new, >0 for update
            return _repo.IsNameExists(model.DivisionName, excludeId);
        }
    }
}
