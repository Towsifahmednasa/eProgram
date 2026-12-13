using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.DAL.Repositories.Office;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Office
{
    public class AreaOfficeValidator : AbstractValidator<AreaOfficeDao>
    {
        private readonly AreaOfficeRepository _repo;

        public AreaOfficeValidator(AreaOfficeRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.RegionalOfficeId)
                .GreaterThan(0)
                .WithMessage("Regional Office is required.");

            RuleFor(x => x.AreaOfficeName)
    .NotEmpty().WithMessage("Area Office Name is required.")
    .MaximumLength(150).WithMessage("Area Office Name must be at most 150 characters.")
    .Must((model, name) =>
        !_repo.IsNameExistsGlobal((name ?? "").Trim(), model.AreaOfficeId))
    .WithMessage("Area Office Name already exists.");

        }
    }
}
