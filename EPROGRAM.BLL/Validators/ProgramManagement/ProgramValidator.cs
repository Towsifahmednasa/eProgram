using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.ProgramManagement
{
    public class ProgramValidator : AbstractValidator<ProgramDao>
    {
        private readonly ProgramRepository _repo;
        private List<ProgramDao>? _cachedPrograms;

        public ProgramValidator(ProgramRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.ProjectName)
                .NotEmpty().WithMessage("Program/Project Name is required.")
                .MaximumLength(200).WithMessage("Program/Project Name must be 200 characters or less.");

            //RuleFor(x => x.ProjectCode)
            //    .NotEmpty().WithMessage("Project Code is required.")
            //    .MaximumLength(50).WithMessage("Project Code must be 50 characters or less.");

            RuleFor(x => x.ShortName)
                .NotEmpty().WithMessage("Short Name is required.")
                .Length(3, 5).WithMessage("Short Name must be 3 to 5 characters long.");

            RuleFor(x => x.ProviderCodePrefix)
                .MaximumLength(5).WithMessage("Provider Code Prefix must be 5 characters or less.");

            RuleFor(x => x.ProjectName)
                .Must((model, name) => !IsNameDuplicate(model, name))
                .WithMessage("Program/Project Name already exists.");

            RuleFor(x => x.ShortName)
                .Must((model, shortName) => !IsShortNameDuplicate(model, shortName))
                .WithMessage("Program Short Name already exists.");

            RuleFor(x => x)
                .Must(m => !m.StartDate.HasValue || !m.EndDate.HasValue || m.StartDate <= m.EndDate)
                .WithMessage("Start Date cannot be greater than End Date.");
        }

        private List<ProgramDao> GetAllPrograms()
        {
            if (_cachedPrograms == null)
            {
                _cachedPrograms = _repo.GetAll(false);
            }

            return _cachedPrograms;
        }

        private bool IsNameDuplicate(ProgramDao model, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            var target = name.Trim();
            return GetAllPrograms().Exists(p =>
                p.ProjectId != model.ProjectId &&
                string.Equals((p.ProjectName ?? string.Empty).Trim(), target, StringComparison.OrdinalIgnoreCase));
        }

        private bool IsShortNameDuplicate(ProgramDao model, string shortName)
        {
            if (string.IsNullOrWhiteSpace(shortName))
            {
                return false;
            }

            var target = shortName.Trim();
            return GetAllPrograms().Exists(p =>
                p.ProjectId != model.ProjectId &&
                string.Equals((p.ShortName ?? string.Empty).Trim(), target, StringComparison.OrdinalIgnoreCase));
        }
    }
}
