using EPROGRAM.DAO.Entities.Stock;
using FluentValidation;
using System.Linq;

namespace EPROGRAM.BLL.Validators.Stock
{
    public class StockPoFoWiseAllocationValidator : AbstractValidator<StockPoFoWiseAllocationDao>
    {
        public StockPoFoWiseAllocationValidator()
        {
            RuleFor(x => x.AreaOfficeId)
                .GreaterThan(0).WithMessage("Area Office is required.");

            RuleFor(x => x.FieldForceUserId)
                .GreaterThan(0).WithMessage("Field Force is required.");

            RuleFor(x => x.AllocationDate)
                .NotNull().WithMessage("Allocation Date is required.");

            RuleFor(x => x.Details)
                .NotNull()
                .Must(d => d != null && d.Any(x => x.ProductId > 0 && x.AssignQuantity > 0))
                .WithMessage("Please add at least one product with Allocation Qty.");

            RuleForEach(x => x.Details).ChildRules(d =>
            {
                d.RuleFor(x => x.ProductId).GreaterThan(0).WithMessage("Product is required.");

                d.RuleFor(x => x.AssignQuantity)
                    .GreaterThan(0).WithMessage("Allocation Qty must be greater than 0.");

                d.RuleFor(x => x.AssignQuantity)
                    .Must((row, qty) => row.CurrentStock <= 0 || qty <= row.CurrentStock)
                    .WithMessage("Allocation Qty cannot exceed Current Stock.");
            });
        }
    }
}
