using EPROGRAM.DAO.Entities.Stock;
using FluentValidation;
using System.Linq;

namespace EPROGRAM.BLL.Validators.Stock
{
    public class StockAllocationValidator : AbstractValidator<StockAllocationDao>
    {
        public StockAllocationValidator()
        {
            RuleFor(x => x.AreaOfficeId)
                .GreaterThan(0).WithMessage("Area Office is required.");

            RuleFor(x => x.AllocationDate)
                .NotNull().WithMessage("Allocation Date is required.");

            //RuleFor(x => x.UserId)
            //    .GreaterThan(0).WithMessage("Field Force is required.");

            RuleFor(x => x.Details)
                .NotNull()
                .Must(d => d != null && d.Any(x => x.ProductId > 0 && x.AssignQuantity > 0))
                .WithMessage("Please add at least one product with Allocation Qty.");

            RuleForEach(x => x.Details).ChildRules(d =>
            {
                d.RuleFor(x => x.ProductId).GreaterThan(0);

                d.RuleFor(x => x.AssignQuantity)
                    .GreaterThan(0).WithMessage("Allocation Qty must be greater than 0.");

                // AvailableQty comes from UI payload; skip validation for now.
                //d.RuleFor(x => x.AssignQuantity)
                //    .Must((row, qty) => qty <= row.AvailableQty)
                //    .WithMessage("Allocation Qty cannot exceed Available Qty.");
            });
        }
    }
}
