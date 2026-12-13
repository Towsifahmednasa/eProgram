using EPROGRAM.DAO.Entities.Office;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Validators.Office
{
    public class AreaOfficeWiseDistrictThanaDetailValidator
        : AbstractValidator<AreaOfficeWiseDistrictThanaDetailDao>
    {
        public AreaOfficeWiseDistrictThanaDetailValidator()
        {
            RuleFor(x => x)
                .Must(d => d.DistrictId.HasValue || d.ThanaId.HasValue)
                .WithMessage("Each mapping row must have District or Thana.");

            RuleFor(x => x.DistrictId)
                .GreaterThan(0)
                .When(x => x.DistrictId.HasValue)
                .WithMessage("Invalid District.");

            RuleFor(x => x.ThanaId)
                .GreaterThan(0)
                .When(x => x.ThanaId.HasValue)
                .WithMessage("Invalid Thana.");
        }
    }

    public class AreaOfficeWiseDistrictThanaValidator
        : AbstractValidator<AreaOfficeWiseDistrictThanaMasterDao>
    {
        public AreaOfficeWiseDistrictThanaValidator()
        {
            RuleFor(x => x.DivisionalOfficeId)
                .GreaterThan(0)
                .WithMessage("Divisional Office is required.");

            RuleFor(x => x.RegionalOfficeId)
                .GreaterThan(0)
                .WithMessage("Regional Office is required.");

            RuleFor(x => x.AreaOfficeId)
                .GreaterThan(0)
                .WithMessage("Area Office is required.");

            RuleFor(x => x.GeoDivisionId)
                .GreaterThan(0)
                .WithMessage("Geo Division is required.");

            RuleFor(x => x.Details)
                .NotNull()
                .Must(list => list != null && list.Any())
                .WithMessage("Please select at least one district or thana.");

            RuleForEach(x => x.Details)
                .SetValidator(new AreaOfficeWiseDistrictThanaDetailValidator());
        }
    }
}
