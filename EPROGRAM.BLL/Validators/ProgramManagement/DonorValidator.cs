using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using FluentValidation;
using System;

namespace EPROGRAM.BLL.Validators.ProgramManagement
{
    public class DonorValidator : AbstractValidator<DonorDao>
    {
        private readonly DonorRepository _repo;

        public DonorValidator(DonorRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.DonorCode)
                .MaximumLength(50).WithMessage("Donor Code must be 50 characters or less.");

            RuleFor(x => x.DonorName)
                .NotEmpty().WithMessage("Donor Name is required.")
                .MaximumLength(200).WithMessage("Donor Name must be 200 characters or less.");

            RuleFor(x => x.DonorType)
                .NotEmpty().WithMessage("Donor Type is required.")
                .Must(t => t == "L" || t == "I")
                .WithMessage("Donor Type must be Local or International.");

            RuleFor(x => x.DonorContactPerson)
                .NotEmpty().WithMessage("Donor Contact Person is required.")
                .MaximumLength(150).WithMessage("Contact Person must be 150 characters or less.");

            RuleFor(x => x.ContactNumber)
                .NotEmpty().WithMessage("Contact Number is required.")
                .MaximumLength(30).WithMessage("Contact Number must be 30 characters or less.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Another donor already exists with the same name.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateCode(model))
                .WithMessage("Another donor already exists with the same code.");
        }

        private bool IsDuplicateName(DonorDao model)
        {
            if (string.IsNullOrWhiteSpace(model.DonorName))
                return false;

            return _repo.IsNameExists(model.DonorName, model.DonorId);
        }

        private bool IsDuplicateCode(DonorDao model)
        {
            if (string.IsNullOrWhiteSpace(model.DonorCode))
                return false;

            return _repo.IsCodeExists(model.DonorCode, model.DonorId);
        }
    }
}
