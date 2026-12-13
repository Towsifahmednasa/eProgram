using EPROGRAM.BLL.Interfaces.Training;
using EPROGRAM.BLL.Validators.Training;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAL.Repositories.Training;
using EPROGRAM.DAO.Entities.Training;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.Training
{
    public class TrainingTeamService : ITrainingTeamService
    {
        private readonly TrainingTeamMasterRepository _masterRepo;
        private readonly TrainingTeamDetailRepository _detailRepo;
        private readonly AuthUserRepository _userRepo;

        public TrainingTeamService(
            TrainingTeamMasterRepository masterRepo,
            TrainingTeamDetailRepository detailRepo,
            AuthUserRepository userRepo)
        {
            _masterRepo = masterRepo;
            _detailRepo = detailRepo;
            _userRepo = userRepo;
        }

        public BaseResponse GetAll()
        {
            try
            {
                var list = _masterRepo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load training teams.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByIdWithMembers(int id)
        {
            try
            {
                var master = _masterRepo.GetById(id);
                if (master == null)
                    return Response.Fail("Training team not found.");

                var members = _detailRepo.GetByMaster(id);
                var userLookup = _userRepo.GetAll(activeStatus: true)
                    .GroupBy(u => u.UserId)
                    .ToDictionary(g => g.Key, g => g.First());

                foreach (var m in members)
                {
                    if (userLookup.TryGetValue(m.UserId, out var user))
                    {
                        m.UserName = user.UserName ?? user.LoginName ?? string.Empty;
                        m.UserCode = user.UserCode ?? string.Empty;
                        m.DesignationName = user.DesignationName ?? string.Empty;
                    }
                }

                master.Members = members;
                master.HasTraining = _masterRepo.HasTraining(id);
                return Response.Ok(master);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load training team.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveWithMembers(TrainingTeamMasterDao model, int currentUserId)
        {
            DataAccessManager? db = null;
            try
            {
                var validator = new TrainingTeamValidator(_masterRepo);
                var validation = validator.Validate(model);

                if (!validation.IsValid)
                {
                    var errors = validation.Errors
                        .Select(e => e.ErrorMessage)
                        .Distinct()
                        .ToList();

                    return Response.Fail("Validation failed.", errors);
                }

                bool isNew = model.TrainingTeamMasterId == 0;

                if (!isNew && !model.IsActive)
                {
                    bool hasTraining = _masterRepo.HasTraining(model.TrainingTeamMasterId);
                    if (hasTraining)
                    {
                        return Response.Fail("Cannot inactivate this training team while training is linked.");
                    }
                }

                db = new DataAccessManager();
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _masterRepo.Insert(model, db);
                    model.TrainingTeamMasterId = newId;
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _masterRepo.Update(model, db);
                    if (!ok)
                    {
                        db.SqlConnectionClose(true);
                        return Response.Fail("Update failed.");
                    }
                }

                if (model.TrainingTeamMasterId > 0)
                {
                    _detailRepo.DeleteByMaster(model.TrainingTeamMasterId, db);
                    foreach (var member in model.Members ?? new List<TrainingTeamDetailDao>())
                    {
                        member.TrainingTeamMasterId = model.TrainingTeamMasterId;
                        _detailRepo.Insert(member, db);
                    }
                }

                string msg = isNew
                    ? "Training team created successfully."
                    : "Training team updated successfully.";

                db.SqlConnectionClose();
                return Response.Ok(model, msg);
            }
            catch (Exception ex)
            {
                try
                {
                    db?.SqlConnectionClose(true);
                }
                catch
                {
                    // ignore rollback/close errors; surface original exception
                }

                return Response.Fail("Failed to save training team.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetEmployeeLookup()
        {
            try
            {
                var users = _userRepo.GetEmployeeDropdown();
                return Response.Ok(users);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load employees.",
                    new List<string> { ex.Message });
            }
        }
    }
}
