using EPROGRAM.DAO.Entities.Provider;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Provider
{
    public class UserWiseProviderAssignValidator : AbstractValidator<UserWiseProviderAssignMasterDao>
    {
        public UserWiseProviderAssignValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("User is required.");

            RuleFor(x => x.ProgramId)
                .GreaterThan(0).WithMessage("Program is required.");

            RuleFor(x => x.Providers)
                .NotNull().WithMessage("Provider list is required.")
                .Must(list => list != null && list.Count > 0)
                .WithMessage("Please add at least one provider.");
        }
    }
}
