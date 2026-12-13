using EPROGRAM.DAL.Repositories.Network;
using EPROGRAM.DAO.Entities.Network;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.Network
{
    public class NetworkValidator : AbstractValidator<NetworkDao>
    {
        private readonly NetworkRepository _repo;

        public NetworkValidator(NetworkRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.NetworkName)
                .NotEmpty().WithMessage("Network Name is required.")
                .MaximumLength(200).WithMessage("Network Name must be 200 characters or less.");

            RuleFor(x => x.NetworkShortName)
                .MaximumLength(10).WithMessage("Network Short Name must be 10 characters or less.");

            RuleFor(x => x)
                .Must(model => !IsDuplicateName(model))
                .WithMessage("Network Name already exists.");
        }

        private bool IsDuplicateName(NetworkDao model)
        {
            if (string.IsNullOrWhiteSpace(model.NetworkName))
                return false;

            int excludeId = model.NetworkId;
            return _repo.IsNameExists(model.NetworkName, excludeId);
        }
    }
}
