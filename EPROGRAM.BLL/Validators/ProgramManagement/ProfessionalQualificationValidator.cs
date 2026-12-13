using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.ProgramManagement
{
    public class ProfessionalQualificationValidator : AbstractValidator<ProfessionalQualificationDao>
    {
        private readonly ProfessionalQualificationRepository _repo;

        public ProfessionalQualificationValidator(ProfessionalQualificationRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.QualificationName)
                .NotEmpty().WithMessage("Qualification Name is required.")
                .MaximumLength(100).WithMessage("Qualification Name must be 100 characters or less.");

            RuleFor(x => x)
                .Must(m => !IsDuplicateName(m))
                .WithMessage("Another professional qualification already exists with the same name.");
        }

        private bool IsDuplicateName(ProfessionalQualificationDao model)
        {
            if (string.IsNullOrWhiteSpace(model.QualificationName))
                return false;

            return _repo.IsNameExists(model.QualificationName, model.QualificationId);
        }
    }
}
