using EPROGRAM.DAL.Repositories.Product;
using EPROGRAM.DAO.Entities.Product;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Product
{
    public class ProductValidator : AbstractValidator<ProductDao>
    {
        private readonly ProductRepository _repo;

        public ProductValidator()
        {
            _repo = new ProductRepository();

            // ---------- ASAP Product Code ----------
            RuleFor(x => x.AsapProductCode)
                .MaximumLength(50).WithMessage("ASAP Product Code must be 50 characters or less.");

            // ---------- Product Name ----------
            RuleFor(x => x.ProductName)
                .NotEmpty().WithMessage("Product Name is required.")
                .MaximumLength(100).WithMessage("Product Name must be 100 characters or less.");

            // ---------- UOM (Required) ----------
            RuleFor(x => x.UOMId)
                .Must(v => v.HasValue && v.Value > 0)
                .WithMessage("UOM is required.");

            // ---------- Product Category (Required) ----------
            RuleFor(x => x.ProductCategoryId)
                .Must(v => v.HasValue && v.Value > 0)
                .WithMessage("Product Category is required.");

            // ---------- Product Type (Required) ----------
            RuleFor(x => x.ProductTypeId)
                .Must(v => v.HasValue && v.Value > 0)
                .WithMessage("Product Type is required.");

            // ---------- Duplicate-name check ----------
            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Product Name already exists.");

            // ---------- Duplicate SAP Product Code check ----------
            RuleFor(x => x)
                .Must(model => !IsDuplicateAsapProductCode(model))
                .WithMessage("SAP Product Code already exists.");
        }

        private bool IsDuplicateName(ProductDao model)
        {
            if (string.IsNullOrWhiteSpace(model.ProductName)) return false;

            // bool IsNameExists(string productName, int excludeId)
            return _repo.IsNameExists(model.ProductName.Trim(), model.ProductId);
        }

        private bool IsDuplicateAsapProductCode(ProductDao model)
        {
            if (string.IsNullOrWhiteSpace(model.AsapProductCode)) return false;

            return _repo.IsAsapProductCodeExists(model.AsapProductCode.Trim(), model.ProductId);
        }
    }
}
