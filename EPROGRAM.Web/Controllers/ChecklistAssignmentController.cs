using EPROGRAM.BLL.Interfaces.Checklist;
using EPROGRAM.BLL.Services.CheckList;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.CheckList;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.CheckList;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ChecklistAssignmentController : Controller
    {
        private readonly IChecklistAssignmentService _service;
        private readonly CheckListSetRepository _setRepo;
        private readonly ProgramRepository _programRepo;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ChecklistAssignment";
        private const string MenuActionName = "ChecklistAssignmentList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public ChecklistAssignmentController()
        {
            _service = new ChecklistAssignmentService();
            _setRepo = new CheckListSetRepository();
            _programRepo = new ProgramRepository();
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
        public IActionResult ChecklistAssignmentList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult ChecklistAssignmentEntry()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(ChecklistAssignmentList));
            }

            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult ChecklistAssignmentEdit(int setId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(ChecklistAssignmentList));
            }

            ViewBag.SetId = setId;
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public IActionResult GetInitData()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            var sets = _setRepo.GetAll(onlyActive: true, onlyLatest: true);
            var programs = _programRepo.GetAll(onlyActive: true);
            return Json(new { success = true, sets, programs });
        }

        [HttpGet]
        public IActionResult GetEditData(int setId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            var resp = _service.GetEditDataBySetId(setId);
            return Json(resp);
        }

        [HttpGet]
        public IActionResult GetProgramsBySetId(int setId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            var resp = _service.GetProgramsBySetId(setId);
            return Json(resp);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            var resp = _service.GetAll();
            return Json(resp);
        }

        public class ChecklistAssignmentSaveRequest
        {
            public List<ChecklistAssignmentMapDao> Mappings { get; set; } = new();
        }

        [HttpPost]
        public IActionResult SaveAll([FromBody] ChecklistAssignmentSaveRequest req)
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue || currentUserId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            var permission = GetMenuPermission(currentUserId);
            if (!permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have add permission." });
            }

            BaseResponse resp = _service.SaveAll(req.Mappings ?? new List<ChecklistAssignmentMapDao>(), currentUserId.Value);
            return Json(resp);
        }

        public class ChecklistAssignmentUpdateRequest
        {
            public int SetId { get; set; }
            public List<int> ProgramIds { get; set; } = new();
            public bool IsActive { get; set; } = true;
        }

        [HttpPost]
        public IActionResult SaveForSet([FromBody] ChecklistAssignmentUpdateRequest req)
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue || currentUserId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            var permission = GetMenuPermission(currentUserId);
            if (!permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            BaseResponse resp = _service.SaveForSet(req.SetId, req.ProgramIds ?? new List<int>(), req.IsActive, currentUserId.Value);
            return Json(resp);
        }

        public class ChecklistAssignmentDeleteRequest
        {
            public int SetId { get; set; }
            public int ProgramId { get; set; }
        }

        [HttpPost]
        public IActionResult DeleteBySetProgram([FromBody] ChecklistAssignmentDeleteRequest req)
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue || currentUserId.Value <= 0)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            var permission = GetMenuPermission(currentUserId);
            if (!permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            BaseResponse resp = _service.DeleteBySetProgram(req.SetId, req.ProgramId, currentUserId.Value);
            return Json(resp);
        }
    }
}
