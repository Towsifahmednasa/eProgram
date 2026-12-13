using EPROGRAM.DAL.Repositories.EventManagement;
using EPROGRAM.DAO.Entities.EventManagement;
using FluentValidation;

namespace EPROGRAM.BLL.Validators.EventManagement
{
    public class EventValidator : AbstractValidator<EventDao>
    {
        private readonly EventRepository _repo;

        public EventValidator(EventRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.EventName)
                .NotEmpty().WithMessage("Event Name is required.")
                .MaximumLength(200).WithMessage("Event Name must be 200 characters or less.");

            RuleFor(x => x)
                .Must(m => !IsDuplicateName(m))
                .WithMessage("Another event already exists with the same name.");
        }

        private bool IsDuplicateName(EventDao model)
        {
            if (string.IsNullOrWhiteSpace(model.EventName))
                return false;

            return _repo.IsNameExists(model.EventName, model.EventId);
        }
    }
}
