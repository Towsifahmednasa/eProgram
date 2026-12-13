using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.ProgramManagement
{
    public class ProviderGroupValidator : AbstractValidator<ProviderGroupDao>
    {
        private readonly ProviderGroupRepository _repo;

        public ProviderGroupValidator(ProviderGroupRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.ProviderGroupName)
                .NotEmpty().WithMessage("Provider Group Name is required.")
                .MaximumLength(200).WithMessage("Provider Group Name must be 200 characters or less.");

            RuleFor(x => x.ShortName)
                .NotEmpty().WithMessage("Short Name is required.")
                .MaximumLength(50).WithMessage("Short Name must be 50 characters or less.");

            RuleFor(x => x)
                .Must(m => !IsDuplicateName(m))
                .WithMessage("Another provider group already exists with the same name.");
        }

        private bool IsDuplicateName(ProviderGroupDao model)
        {
            if (string.IsNullOrWhiteSpace(model.ProviderGroupName))
                return false;

            return _repo.IsNameExists(model.ProviderGroupName, model.ProviderGroupId);
        }
    }
}
