using System.Collections.Generic;
using System.Linq;
using EPROGRAM.DAO.Entities.Training;
using EPROGRAM.DAL.Repositories.Training;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Training
{
    public class TrainingTeamValidator : AbstractValidator<TrainingTeamMasterDao>
    {
        private readonly TrainingTeamMasterRepository _repo;

        public TrainingTeamValidator(TrainingTeamMasterRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.TrainingName)
                .NotEmpty().WithMessage("Training Team Name is required.")
                .MaximumLength(200).WithMessage("Training Team Name must be 200 characters or less.")
                .Must((model, _) => !IsDuplicateName(model))
                .WithMessage("Another team already exists with the same name.");

            RuleFor(x => x.Members)
                .NotNull().WithMessage("Please add at least one employee.")
                .Must(m => m != null && m.Any()).WithMessage("Please add at least one employee.")
                .Must(m => m != null && m.Select(x => x.UserId).Distinct().Count() == m.Count)
                .WithMessage("Duplicate employees are not allowed.");

            RuleForEach(x => x.Members)
                .SetValidator(new TrainingTeamDetailValidator());
        }

        private bool IsDuplicateName(TrainingTeamMasterDao model)
        {
            if (string.IsNullOrWhiteSpace(model.TrainingName))
                return false;

            int excludeId = model.TrainingTeamMasterId;
            return _repo.IsNameExists(model.TrainingName, excludeId);
        }
    }

    public class TrainingTeamDetailValidator : AbstractValidator<TrainingTeamDetailDao>
    {
        public TrainingTeamDetailValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("Employee is required.");
        }
    }
}
