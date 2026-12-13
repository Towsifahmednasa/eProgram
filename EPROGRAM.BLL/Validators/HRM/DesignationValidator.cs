using EPROGRAM.DAL.Repositories.HRM;
using EPROGRAM.DAO.Entities.HRM;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.HRM
{
    public class DesignationValidator : AbstractValidator<DesignationDao>
    {
        private readonly DesignationRepository _repo;

        public DesignationValidator(DesignationRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.DesignationName)
                .NotEmpty().WithMessage("Designation Name is required.")
                .MaximumLength(150).WithMessage("Designation Name must be 150 characters or less.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Designation Name already exists.");
        }

        private bool IsDuplicateName(DesignationDao model)
        {
            if (string.IsNullOrWhiteSpace(model.DesignationName))
                return false;

            int excludeId = model.DesignationId; // 0 for new, >0 for update
            return _repo.IsNameExists(model.DesignationName, excludeId);
        }
    }
}
