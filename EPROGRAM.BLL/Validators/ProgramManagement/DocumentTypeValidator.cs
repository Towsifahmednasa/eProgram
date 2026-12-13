using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.ProgramManagement
{
    public class DocumentTypeValidator : AbstractValidator<DocumentTypeDao>
    {
        private readonly DocumentTypeRepository _repo;

        public DocumentTypeValidator(DocumentTypeRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.DocumentTypeName)
                .NotEmpty().WithMessage("Document Type Name is required.")
                .MaximumLength(150).WithMessage("Document Type Name must be 150 characters or less.");

            // Code is optional in your table (nullable), so we only validate when provided
            RuleFor(x => x.DocumentTypeCode)
                .MaximumLength(50).WithMessage("Document Type Code must be 50 characters or less.")
                .When(x => !string.IsNullOrWhiteSpace(x.DocumentTypeCode));

            // Duplicate checks
            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Another document type already exists with the same name.");

            //RuleFor(x => x)
            //    .Must(model => !IsDuplicateCode(model))
            //    .WithMessage("Another document type already exists with the same code.")
            //    .When(x => !string.IsNullOrWhiteSpace(x.DocumentTypeCode));
        }

        private bool IsDuplicateName(DocumentTypeDao model)
        {
            if (string.IsNullOrWhiteSpace(model.DocumentTypeName))
                return false;

            return _repo.IsNameExists(model.DocumentTypeName, model.DocumentTypeId);
        }

        //private bool IsDuplicateCode(DocumentTypeDao model)
        //{
        //    if (string.IsNullOrWhiteSpace(model.DocumentTypeCode))
        //        return false;

        //    return _repo.IsCodeExists(model.DocumentTypeCode, model.DocumentTypeId);
        //}
    }
}
