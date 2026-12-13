using EPROGRAM.DAL.Repositories.Product;
using EPROGRAM.DAO.Entities.Product;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Product
{
    public class ProductTypeValidator : AbstractValidator<ProductTypeDao>
    {
        private readonly ProductTypeRepository _repo;

        public ProductTypeValidator(ProductTypeRepository? repo = null)
        {
            _repo = repo ?? new ProductTypeRepository();

            RuleFor(x => x.ProductTypeName)
                .NotEmpty().WithMessage("Product Type Name is required.")
                .MaximumLength(100).WithMessage("Product Type Name must be 100 characters or less.");

            RuleFor(x => x.ProductTypeId)
                .GreaterThanOrEqualTo(0).WithMessage("Invalid Product Type ID.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Product Type Name already exists.");
        }

        private bool IsDuplicateName(ProductTypeDao model)
        {
            if (string.IsNullOrWhiteSpace(model.ProductTypeName))
                return false;

            return _repo.IsNameExists(model.ProductTypeName.Trim(), model.ProductTypeId);
        }
    }
}
