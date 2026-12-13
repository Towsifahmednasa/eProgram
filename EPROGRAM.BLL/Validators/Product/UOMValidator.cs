using EPROGRAM.DAL.Repositories.Product;
using EPROGRAM.DAO.Entities.Product;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Product
{
    public class UOMValidator : AbstractValidator<UOMDao>
    {
        private readonly UOMRepository _repo;

        public UOMValidator(UOMRepository? repo = null)
        {
            _repo = repo ?? new UOMRepository();

            RuleFor(x => x.UOM)
                .NotEmpty().WithMessage("UOM is required.")
                .MaximumLength(50).WithMessage("UOM must be 50 characters or less.");

            RuleFor(x => x.UOMId)
                .GreaterThanOrEqualTo(0).WithMessage("Invalid UOM ID.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("UOM already exists.");
        }

        private bool IsDuplicateName(UOMDao model)
        {
            if (string.IsNullOrWhiteSpace(model.UOM))
                return false;

            return _repo.IsNameExists(model.UOM.Trim(), model.UOMId);
        }
    }
}
