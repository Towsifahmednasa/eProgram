using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.DAL.Repositories.Geo;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Geo
{
    public class GeoThanaValidator : AbstractValidator<GeoThanaDao>
    {
        private readonly GeoThanaRepository _repo;

        public GeoThanaValidator()
        {
            _repo = new GeoThanaRepository();

            // ---------- Parent: District ----------
            RuleFor(x => x.DistrictId)
                .GreaterThan(0)
                .WithMessage("District is required.");

            // ---------- Thana Name ----------
            RuleFor(x => x.ThanaName)
                .NotEmpty().WithMessage("Thana Name is required.")
                .MaximumLength(150).WithMessage("Thana Name must be 150 characters or less.");

            // ---------- Thana Type (exactly one) ----------
            //RuleFor(x => x)
            //    .Must(ExactlyOneTypeSelected)
            //    .WithMessage("Please select exactly one thana type (City Corporation / Pourashava / General Thana).");

            // ---------- Duplicate-name check ----------
            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Thana Name already exists under this District.");
        }

        //private bool ExactlyOneTypeSelected(GeoThanaDao model)
        //{
        //    int count = 0;
        //    if (model.IsCityCorporation) count++;
        //    if (model.IsPourosova) count++;
        //    if (model.IsGeneralThana) count++;

        //    // ????? true ???
        //    return count == 1;
        //}

        private bool IsDuplicateName(GeoThanaDao model)
        {
            if (model.DistrictId <= 0) return false;
            if (string.IsNullOrWhiteSpace(model.ThanaName)) return false;

            return _repo.IsNameExistsByDistrict(model.DistrictId, model.ThanaName, model.ThanaId);
        }
    }
}
