using EPROGRAM.DAO.Entities.ProjectionTarget;
using FluentValidation;
using System.Linq;

namespace EPROGRAM.BLL.Validators.ProjectionTarget
{
    public class ProjectionTargetValidator : AbstractValidator<ProjectionTargetDao>
    {
        public ProjectionTargetValidator()
        {
            RuleFor(x => x.FinancialYearId)
                .GreaterThan(0).WithMessage("Financial Year is required.");

            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Product is required.");

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0).WithMessage("Unit Price must be greater than 0.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0.");

            RuleFor(x => x.YearlyTarget)
                .GreaterThan(0).WithMessage("Target Amount must be greater than 0.");

            RuleFor(x => x.Details)
                .NotNull()
                .Must(x => x != null && x.Any())
                .WithMessage("Please calculate monthly target before save.");

            RuleForEach(x => x.Details).ChildRules(d =>
            {
                d.RuleFor(x => x.MonthSequence)
                    .GreaterThan(0).WithMessage("Month sequence is required.");

                d.RuleFor(x => x.MonthName)
                    .NotEmpty().WithMessage("Month name is required.");

                d.RuleFor(x => x.TargetQty)
                    .GreaterThanOrEqualTo(0).WithMessage("Target quantity cannot be negative.");

                d.RuleFor(x => x.TargetAmount)
                    .GreaterThanOrEqualTo(0).WithMessage("Target amount cannot be negative.");
            });
        }
    }
}
