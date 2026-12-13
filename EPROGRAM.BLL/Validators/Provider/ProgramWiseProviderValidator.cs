using System.Linq;
using EPROGRAM.DAO.Entities.Provider;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Provider
{
    public class ProgramWiseProviderValidator : AbstractValidator<ProgramWiseProviderMasterDao>
    {
        public ProgramWiseProviderValidator()
        {
            RuleFor(x => x.ProgramId)
                .GreaterThan(0)
                .WithMessage("Program is required.");

            RuleFor(x => x.Providers)
                .NotNull().WithMessage("Please add at least one provider.")
                .Must(p => p != null && p.Any()).WithMessage("Please add at least one provider.")
                .Must(p => p != null && p.Select(x => x.ProviderId).Distinct().Count() == p.Count)
                .WithMessage("Duplicate providers are not allowed.");

            RuleForEach(x => x.Providers)
                .SetValidator(new ProgramWiseProviderDetailValidator());
        }
    }

    public class ProgramWiseProviderDetailValidator : AbstractValidator<ProgramWiseProviderDetailDao>
    {
        public ProgramWiseProviderDetailValidator()
        {
            RuleFor(x => x.ProviderId)
                .GreaterThan(0)
                .WithMessage("Provider is required.");
        }
    }
}
