using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAL.Repositories.Auth;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Auth
{
    public class AuthUserValidator : AbstractValidator<AuthUserDao>
    {
        private readonly AuthUserRepository _repo;

        public AuthUserValidator(AuthUserRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("User Name is required.")
                .MaximumLength(150).WithMessage("User Name must be 150 characters or less.");

            RuleFor(x => x.LoginName)
                .NotEmpty().WithMessage("Login Name is required.")
                .MaximumLength(100).WithMessage("Login Name must be 100 characters or less.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateLoginName(model))
                .WithMessage("Login Name already exists.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateMobileNo(model))
                .WithMessage("Mobile No already exists.");

            RuleFor(x => x.ProgramIds)
                .NotNull().WithMessage("Program is required.")
                .Must(list => list != null && list.Count > 0)
                .WithMessage("Program is required.");

            //RuleFor(x => x.UserRoleId)
            //    .GreaterThan(0).WithMessage("User Role is required.");

            //RuleFor(x => x.Email)
            //    .MaximumLength(150)
            //    .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email))
            //    .WithMessage("Invalid email format.");

            //RuleFor(x => x.MobileNo)
            //    .MaximumLength(20)
            //    .WithMessage("Mobile number must be 20 characters or less.");

            // New user: password required
            RuleFor(x => x.PasswordHash)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(5).WithMessage("Password must be at least 5 characters.")
                .When(x => x.UserId == 0);
        }

        private bool IsDuplicateLoginName(AuthUserDao model)
        {
            if (string.IsNullOrWhiteSpace(model.LoginName))
                return false;

            return _repo.IsLoginNameExists(model.LoginName, model.UserId);
        }

        private bool IsDuplicateMobileNo(AuthUserDao model)
        {
            if (string.IsNullOrWhiteSpace(model.MobileNo))
                return false;

            return _repo.IsMobileNoExists(model.MobileNo, model.UserId);
        }
    }
}
