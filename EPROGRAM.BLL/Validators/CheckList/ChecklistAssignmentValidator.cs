
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.DAO.Entities.CheckList;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.CheckList
{
    public class ChecklistAssignmentValidator
        : AbstractValidator<List<ChecklistAssignmentMapDao>>
    {
        public ChecklistAssignmentValidator()
        {
            RuleFor(x => x)
                .NotNull().WithMessage("Assignment list is required.")
                .Must(x => x.Any()).WithMessage("At least one checklist–program mapping is required.");

            RuleForEach(x => x).ChildRules(m =>
            {
                m.RuleFor(p => p.SetId)
                    .GreaterThan(0).WithMessage("SetId must be greater than zero.");

                m.RuleFor(p => p.ProgramId)
                    .GreaterThan(0).WithMessage("ProgramId must be greater than zero.");
            });
        }
    }
}
