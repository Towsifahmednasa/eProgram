using EPROGRAM.DAO.Entities.StockIn;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Validators.StockIn
{
    public class StockInValidator : AbstractValidator<StockInDao>
    {
        public StockInValidator()
        {
            RuleFor(x => x.AreaOfficeId)
                .GreaterThan(0).WithMessage("Area Office is required.");

            RuleFor(x => x.ChallanNo)
                .NotEmpty().WithMessage("Challan No is required.");

            RuleFor(x => x.ChallanDate)
                .NotNull().WithMessage("Challan Date is required.");

            RuleFor(x => x.Details)
                .NotNull()
                .Must(d => d != null && d.Any(x => x.ProductId > 0 && x.Qty > 0))
                .WithMessage("Please add at least one product with Qty.");

            RuleForEach(x => x.Details).ChildRules(d =>
            {
                d.RuleFor(x => x.ProductId).GreaterThan(0).WithMessage("Product is required.");
                d.RuleFor(x => x.Qty).GreaterThan(0).WithMessage("Qty must be greater than 0.");
            });
        }
    }
}
