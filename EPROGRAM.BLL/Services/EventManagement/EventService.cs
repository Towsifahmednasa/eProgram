using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.EventManagement;
using EPROGRAM.BLL.Validators.EventManagement;
using EPROGRAM.DAL.Repositories.EventManagement;
using EPROGRAM.DAO.Entities.EventManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.EventManagement
{
    public class EventService : IEventService
    {
        private readonly EventRepository _repo;
        private readonly EventValidator _validator;

        public EventService(EventRepository repo)
        {
            _repo = repo;
            _validator = new EventValidator(repo);
        }

        public BaseResponse GetAll()
        {
            try { return Response.Ok(_repo.GetAll()); }
            catch (Exception ex) { return Response.Fail("Failed to load events.", new List<string> { ex.Message }); }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var data = _repo.GetById(id);
                if (data == null) return Response.Fail("Event not found.");
                return Response.Ok(data);
            }
            catch (Exception ex) { return Response.Fail("Failed to load event.", new List<string> { ex.Message }); }
        }

        public BaseResponse Save(EventDao model, int currentUserId)
        {
            try
            {
                var vr = _validator.Validate(model);
                if (!vr.IsValid)
                    return Response.Fail("Validation failed.", vr.Errors.Select(e => e.ErrorMessage).ToList());

                bool isNew = model.EventId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.EventId = newId;
                    return Response.Ok(model, "Event created successfully.");
                }

                model.UpdateBy = currentUserId;
                bool ok = _repo.Update(model);
                if (!ok) return Response.Fail("Update failed.");
                return Response.Ok(model, "Event updated successfully.");
            }
            catch (Exception ex) { return Response.Fail("Failed to save event.", new List<string> { ex.Message }); }
        }
    }
}
