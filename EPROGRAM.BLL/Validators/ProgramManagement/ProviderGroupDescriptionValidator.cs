using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.ProgramManagement
{
    public class ProviderGroupDescriptionValidator : AbstractValidator<ProviderGroupDescriptionDao>
    {
        private readonly ProviderGroupDescriptionRepository _repo;

        public ProviderGroupDescriptionValidator(ProviderGroupDescriptionRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.ProviderGroupDescriptionName)
                .NotEmpty().WithMessage("Provider Group Description Name is required.")
                .MaximumLength(200).WithMessage("Name must be 200 characters or less.");

            RuleFor(x => x.ShortName)
                .MaximumLength(50).WithMessage("Short Name must be 50 characters or less.");

            RuleFor(x => x.DescriptionCode)
                .MaximumLength(50).WithMessage("Description Code must be 50 characters or less.")
                .When(x => !string.IsNullOrWhiteSpace(x.DescriptionCode));

            RuleFor(x => x.GroupType)
                .NotEmpty().WithMessage("Group Type is required.");

            // duplicate checks

            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Another provider group already exists with the same name.");

            //RuleFor(x => x)
            //    .Must(model => !IsDuplicateShortName(model))
            //    .WithMessage("Another provider group already exists with the same short name.");

            //RuleFor(x => x)
            //    .Must(model => !IsDuplicateCode(model))
            //    .WithMessage("Another provider group already exists with the same code.");
        }

        private bool IsDuplicateName(ProviderGroupDescriptionDao model)
        {
            if (string.IsNullOrWhiteSpace(model.ProviderGroupDescriptionName))
                return false;

            return _repo.IsNameExists(
                model.ProviderGroupDescriptionName,
                model.ProviderGroupDescriptionId);
        }

        //private bool IsDuplicateShortName(ProviderGroupDescriptionDao model)
        //{
        //    if (string.IsNullOrWhiteSpace(model.ShortName))
        //        return false;

        //    return _repo.IsShortNameExists(
        //        model.ShortName,
        //        model.ProviderGroupDescriptionId);
        //}

        //private bool IsDuplicateCode(ProviderGroupDescriptionDao model)
        //{
        //    if (string.IsNullOrWhiteSpace(model.DescriptionCode))
        //        return false;

        //    return _repo.IsCodeExists(
        //        model.DescriptionCode,
        //        model.ProviderGroupDescriptionId);
        //}
    }
}
