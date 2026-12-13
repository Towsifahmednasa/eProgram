using EPROGRAM.DAL.Repositories.Product;
using EPROGRAM.DAO.Entities.Product;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Product
{
    public class ProductCategoryValidator : AbstractValidator<ProductCategoryDao>
    {
        private readonly ProductCategoryRepository _repo;

        public ProductCategoryValidator(ProductCategoryRepository? repo = null)
        {
            _repo = repo ?? new ProductCategoryRepository();

            RuleFor(x => x.CategoryName)
                .NotEmpty().WithMessage("Category Name is required.")
                .MaximumLength(100).WithMessage("Category Name must be 100 characters or less.");

            RuleFor(x => x.ProductCategoryId)
                .GreaterThanOrEqualTo(0).WithMessage("Invalid Product Category ID.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Category Name already exists.");
        }

        private bool IsDuplicateName(ProductCategoryDao model)
        {
            if (string.IsNullOrWhiteSpace(model.CategoryName))
                return false;

            return _repo.IsNameExists(model.CategoryName.Trim(), model.ProductCategoryId);
        }
    }
}
