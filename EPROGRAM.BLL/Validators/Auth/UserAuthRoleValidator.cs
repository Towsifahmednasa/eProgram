using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAO.Entities.Auth;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Auth
{
    public class UserAuthRoleValidator : AbstractValidator<UserAuthRoleDao>
    {
        private readonly UserAuthRoleRepository _repo;

        public UserAuthRoleValidator(UserAuthRoleRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.RoleName)
                .NotEmpty().WithMessage("Role Name is required.")
                .MaximumLength(150).WithMessage("Role Name must be 150 characters or less.");

            RuleFor(x => x.RoleId)
                .GreaterThanOrEqualTo(0).WithMessage("Invalid Role Id.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Role Name already exists.");
        }

        private bool IsDuplicateName(UserAuthRoleDao model)
        {
            if (string.IsNullOrWhiteSpace(model.RoleName))
                return false;

            return _repo.IsRoleNameExists(model.RoleName, model.RoleId);
        }
    }
}
