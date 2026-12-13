using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.ProgramManagement
{
    public class ProjectKeyIndicatorValidator : AbstractValidator<ProjectKeyIndicatorDao>
    {
        private readonly ProjectKeyIndicatorRepository _repo;

        public ProjectKeyIndicatorValidator(ProjectKeyIndicatorRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.IndicatorName)
                .NotEmpty().WithMessage("Indicator Name is required.")
                .MaximumLength(200).WithMessage("Indicator Name must be 200 characters or less.");

            //RuleFor(x => x.ShortName)
            //    .NotEmpty().WithMessage("Short Name is required.")
            //    .MaximumLength(50).WithMessage("Short Name must be 50 characters or less.");

            //RuleFor(x => x.Remarks)
            //    .NotEmpty().WithMessage("Remarks is required.")
            //    .MaximumLength(500).WithMessage("Remarks must be 500 characters or less.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Another indicator already exists with the same name.");
        }

        private bool IsDuplicateName(ProjectKeyIndicatorDao model)
        {
            if (string.IsNullOrWhiteSpace(model.IndicatorName))
                return false;

            return _repo.IsNameExists(model.IndicatorName, model.ProjectKeyIndicatorId);
        }
    }
}
