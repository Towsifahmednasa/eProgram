using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.DAL.Repositories.Geo;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Geo
{
    public class GeoDistrictValidator : AbstractValidator<GeoDistrictDao>
    {
        private readonly GeoDistrictRepository _repo;

        public GeoDistrictValidator()
        {
            _repo = new GeoDistrictRepository();

            // Parent: Geo Division
            RuleFor(x => x.DivisionId)
                .GreaterThan(0).WithMessage("Geo Division is required.");

            // Name
            RuleFor(x => x.DistrictName)
                .NotEmpty().WithMessage("Geo District Name is required.")
                .MaximumLength(150).WithMessage("Geo District Name must be 150 characters or less.");

            // Duplicate-name check under same division
            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Geo District Name already exists under this Geo Division.");
        }

        private bool IsDuplicateName(GeoDistrictDao model)
        {
            if (model.DivisionId <= 0) return false;
            if (string.IsNullOrWhiteSpace(model.DistrictName)) return false;

            // Signature ধরে নিচ্ছি:
            // bool IsNameExists(int divisionId, string districtName, int excludeId)
            return _repo.IsNameExists(model.DivisionId, model.DistrictName, model.DistrictId);
        }
    }
}
