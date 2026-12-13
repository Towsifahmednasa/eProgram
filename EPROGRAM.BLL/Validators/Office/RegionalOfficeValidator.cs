using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.DAO.Entities.Office.EPROGRAM.DAO.Entities.Office;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Office
{
    public class RegionalOfficeValidator : AbstractValidator<RegionalOfficeDao>
    {
        private readonly RegionalOfficeRepository _repo;

        public RegionalOfficeValidator(RegionalOfficeRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.DivisionalOfficeId)
                .GreaterThan(0).WithMessage("Divisional Office is required.");

            RuleFor(x => x.RegionalOfficeName)
                .NotEmpty().WithMessage("Regional Office Name is required.")
                .MaximumLength(150).WithMessage("Regional Office Name must be 150 characters or less.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Regional Office Name already exists under this Divisional Office.");
        }

        private bool IsDuplicateName(RegionalOfficeDao model)
        {
            if (model.DivisionalOfficeId <= 0) return false;
            if (string.IsNullOrWhiteSpace(model.RegionalOfficeName)) return false;

            return _repo.IsNameExists(model.DivisionalOfficeId, model.RegionalOfficeName, model.RegionalOfficeId);
        }
    }
}
