using EPROGRAM.BLL.Interfaces.Training;
using EPROGRAM.BLL.Services.Training;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Training;
using EPROGRAM.DAO.Entities.Training;
using EPROGRAM.DAO.Entities.StockIn;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class TrainingController : Controller
    {
        private readonly ITrainingInfo _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "Training";
        private const string MenuActionName = "TrainingList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public TrainingController()
        {
            var repo = new TrainingInfoRepository();
            _service = new TrainingInfoService(repo);
        }

        private MenuPermission GetMenuPermission(int? loginUserId)
        {
            var permission = new MenuPermission();
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return permission;
            }

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                var dt = db.GetDataTable(
                    PermissionSpName,
                    new List<SqlParameter>
                    {
                        new SqlParameter("@LoginUserId", loginUserId.Value),
                        new SqlParameter("@ControllerName", MenuControllerName),
                        new SqlParameter("@ActionName", MenuActionName)
                    });

                if (dt == null || dt.Rows.Count == 0)
                {
                    return permission;
                }

                DataRow row = dt.Rows[0];
                permission.CanAdd = row["CanAdd"] != DBNull.Value && Convert.ToBoolean(row["CanAdd"]);
                permission.CanEdit = row["CanEdit"] != DBNull.Value && Convert.ToBoolean(row["CanEdit"]);
                permission.CanView = row["CanView"] != DBNull.Value && Convert.ToBoolean(row["CanView"]);
                return permission;
            }
            catch
            {
                return permission;
            }
            finally
            {
                db.SqlConnectionClose();
            }
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("TrainingList");
        }

        [HttpGet]
        public IActionResult TrainingList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult TrainingEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(TrainingList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(TrainingList));
            }

            ViewBag.TrainingInfoMasterId = id;
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        // --------- DDL ----------
        [HttpGet]
        public JsonResult GetProgramDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            BaseResponse resp = _service.GetProgramDDL();
            if (!resp.Success) return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<TrainingProgramDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<TrainingProgramDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetTrainingTeamDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            BaseResponse resp = _service.GetTrainingTeamDDL();
            if (!resp.Success) return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<TrainingTeamDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<TrainingTeamDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetCostParticularDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            BaseResponse resp = _service.GetCostParticularDDL();
            if (!resp.Success) return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<TrainingCostParticularDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<TrainingCostParticularDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetProductDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            BaseResponse resp = _service.GetProductDDL();
            if (!resp.Success) return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<ProductDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProductDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetProviderTrainingList(string? trainingType)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            BaseResponse resp = _service.GetProviderTrainingList(trainingType);
            if (!resp.Success) return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<TrainingParticipantDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<TrainingParticipantDao>() });
        }

        [HttpGet]
        public JsonResult GetTrainingEntryProgramWiseUserDropdown()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            BaseResponse resp = _service.GetTrainingEntryProgramWiseUserDropdown();
            if (!resp.Success) return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<EPROGRAM.DAO.Entities.Auth.AuthUserDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<EPROGRAM.DAO.Entities.Auth.AuthUserDao>() });
        }

        [HttpGet]
        public JsonResult GetPoFoUserDDL(int? programId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            BaseResponse resp = _service.GetPoFoUserDDL(programId);
            if (!resp.Success) return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<TrainingPoFoUserDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<TrainingPoFoUserDDLDao>() });
        }

        // --------- CRUD ----------
        [HttpGet]
        public JsonResult GetAll()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetAll(loginUserId);
            if (!resp.Success) return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<List<TrainingInfoMasterDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<TrainingInfoMasterDao>() });
        }

        [HttpGet]
        public JsonResult GetByIdWithDetails(int id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetByIdWithDetails(id);
            if (!resp.Success) return Json(new { success = false, message = resp.Message, errors = resp.Errors });

            var s = resp as SuccessResponse<TrainingInfoMasterDao>;
            return Json(new { success = true, data = s?.Data });
        }

        [HttpPost]
        public JsonResult SaveWithDetails([FromBody] TrainingInfoMasterDao model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            bool isEdit = model.TrainingInfoMasterId > 0;
            if (isEdit && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });
            if (!isEdit && !permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            bool isNew = model.TrainingInfoMasterId == 0;

            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(model.TrainingName)) errors.Add("Training Title is required.");
            if (model.ProgramId <= 0) errors.Add("Program is required.");
            if (model.FromDate == null) errors.Add("From Date is required.");
            if (model.ToDate == null) errors.Add("To Date is required.");
            if (model.FromDate != null && model.ToDate != null && model.ToDate.Value.Date < model.FromDate.Value.Date)
                errors.Add("To Date cannot be earlier than From Date.");
            if (model.TrainingTeamMasterId <= 0) errors.Add("Training Team is required.");
            if (string.IsNullOrWhiteSpace(model.TrainingType)) errors.Add("Training Type is required.");

            // normalize trainers
            var trainers = (model.Trainers ?? new List<TrainerInfoDao>())
                .Where(t => !string.IsNullOrWhiteSpace(t.TrainerName) || !string.IsNullOrWhiteSpace(t.TrainerType))
                .Select(t => new TrainerInfoDao
                {
                    TrainerInfoId = t.TrainerInfoId,
                    TrainerName = (t.TrainerName ?? "").Trim(),
                    TrainerType = (t.TrainerType ?? "").Trim()
                })
                .ToList();

            // normalize costs (optional group, validate only for rows that have any value)
            var costs = (model.Costs ?? new List<TrainingCostInfoDao>())
                .Where(c => c.ParticularId > 0)
                .Select(c => new TrainingCostInfoDao
                {
                    TrainigCostInfoId = c.TrainigCostInfoId,
                    ParticularId = c.ParticularId,
                    TrainingCost = c.TrainingCost,
                    CostAttachment = string.IsNullOrWhiteSpace(c.CostAttachment) ? null : c.CostAttachment,
                    CostDescription = string.IsNullOrWhiteSpace(c.CostDescription) ? null : c.CostDescription
                })
                .ToList();

            var participants = (model.Participants ?? new List<TrainingParticipantDao>())
                .Where(p => p.ProviderId > 0)
                .Select(p => new TrainingParticipantDao
                {
                    TrainingParticipantDetailId = p.TrainingParticipantDetailId,
                    TrainingParticipantRequestId = p.TrainingParticipantRequestId,
                    ProviderId = p.ProviderId,
                    Status = string.IsNullOrWhiteSpace(p.Status) ? "Selected" : p.Status,
                    ProposedPoFoUserId = p.ProposedPoFoUserId,
                    ProposedPoFoUserName = p.ProposedPoFoUserName
                })
                .ToList();

            var approvals = (model.ApprovalFlows ?? new List<TrainingParticipantApprovalDao>())
                .Where(a => a.Step > 0 && a.UserId > 0)
                .Select(a => new TrainingParticipantApprovalDao
                {
                    TrainingParticipantApprovalId = a.TrainingParticipantApprovalId,
                    TrainingParticipantRequestId = a.TrainingParticipantRequestId,
                    Step = a.Step,
                    UserId = a.UserId,
                    UserName = a.UserName,
                    Status = a.Status,
                    ActionByUserId = a.ActionByUserId,
                    ActionAt = a.ActionAt
                })
                .ToList();

            // normalize materials
            var materials = (model.Materials ?? new List<TrainingMaterialInfoDao>())
                .Where(m => m.ProductId > 0 && m.MaterialQuantity > 0)
                .ToList();

            errors = errors.Distinct().ToList();
            if (errors.Count > 0)
            {
                return Json(new { success = false, message = "Validation failed.", errors });
            }

            // write normalized lists back to model so repository uses clean data
            model.TrainingName = (model.TrainingName ?? "").Trim();
            model.Trainers = trainers;
            model.Costs = costs;
            model.Materials = materials;
            model.Participants = participants;
            model.ApprovalFlows = approvals;

            if (model.TrainingInfoMasterId > 0)
            {
                var repoCheck = new TrainingInfoRepository();
                var existingHeader = repoCheck.GetById(model.TrainingInfoMasterId);
                if (existingHeader != null)
                {
                    var st = (existingHeader.ApprovalStatus ?? string.Empty).Trim().ToLower();
                    if (st == "cancel" || st == "cancelled")
                    {
                        return Json(new { success = false, message = "Cancelled training cannot be edited." });
                    }
                }
            }

            try
            {
                var repo = new TrainingInfoRepository();
                int id = repo.SaveWithDetails(model, userId.Value);

                return Json(new
                {
                    success = true,
                    message = isNew ? "Training created successfully." : "Training updated successfully.",
                    id
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to save training.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            if (!permission.CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });

            BaseResponse resp = _service.Delete(id, userId.Value);
            return Json(new { success = resp.Success, message = resp.Message, errors = resp.Errors });
        }
        [HttpPost]
        public JsonResult Cancel([FromBody] CancelTrainingRequest model)
        {
            if (model == null || model.TrainingInfoMasterId <= 0)
                return Json(new { success = false, message = "Invalid training id." });

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            if (!permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission to cancel training." });

            BaseResponse resp = _service.Cancel(model.TrainingInfoMasterId, userId.Value, model.Remarks);
            return Json(new { success = resp.Success, message = resp.Message, errors = resp.Errors });
        }

        public class CancelTrainingRequest
        {
            public int TrainingInfoMasterId { get; set; }
            public string? Remarks { get; set; }
        }
    }
}