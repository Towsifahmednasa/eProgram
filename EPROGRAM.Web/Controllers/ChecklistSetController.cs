using EPROGRAM.BLL.Interfaces.Checklist;
using EPROGRAM.BLL.Services.CheckList;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.CheckList;
using EPROGRAM.DAO.Entities.CheckList;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System;
using System.Linq;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ChecklistSetController : Controller
    {
        private readonly ICheckListSetService _service;
        private readonly CheckListQuestionBankRepository _qRepo;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ChecklistSet";
        private const string MenuActionName = "ChecklistSetList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        // if you are not using DI container yet:
        public ChecklistSetController()
        {
            _service = new CheckListSetService(
                new CheckListSetRepository());

            // For loading question bank when creating a NEW set
            _qRepo = new CheckListQuestionBankRepository();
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

        public IActionResult ChecklistSetEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(ChecklistSetList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view permission.";
                return RedirectToAction(nameof(ChecklistSetList));
            }

            ViewBag.SetId = id ?? 0;
            return View();
        }

        public IActionResult ChecklistSetList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        #region Ajax

        [HttpGet]
        public IActionResult GetAll(bool onlyActive = true, bool onlyLatest = true)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            var resp = _service.GetAll(onlyActive, onlyLatest);
            return Json(resp);
        }

        [HttpGet]
        public IActionResult GetById(int id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            var resp = _service.GetByIdWithQuestions(id);
            return Json(resp);
        }

        [HttpGet]
        public IActionResult GetQuestionsForSet(int id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            var resp = _service.GetQuestionsForSet(id);
            return Json(resp);
        }

        [HttpGet]
        public IActionResult HasSubmission(int id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            var resp = _service.HasSubmission(id);
            return Json(resp);
        }

        [HttpPost]
        public IActionResult SaveWithQuestions([FromBody] CheckListSetDao model)
        {
            if (model == null)
            {
                return Json(new { success = false, message = "Invalid payload." });
            }

            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEdit = model.SetId > 0;
            if (isEdit && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }

            if (!isEdit && !permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have add permission." });
            }

            // user id from Session
            int currentUserId = loginUserId ?? 0;
            BaseResponse resp = _service.SaveWithQuestions(model, currentUserId);
            return Json(resp);
        }

        /// <summary>
        /// Used by ChecklistSetEntry page to load:
        /// - NEW set (id == 0)  -> only header defaults + all questions from bank
        /// - EXISTING set (id > 0) -> header + questions for that version
        /// Returns a simple { success, data, message } object for the JS.
        /// </summary>
        [HttpGet]
        public IActionResult GetForEntry(int id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            if (id <= 0 && !permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have add permission." });
            }

            if (id > 0 && !permission.CanView)
            {
                if (!permission.CanEdit)
                {
                    return Json(new { success = false, message = "You do not have view permission." });
                }
            }

            try
            {
                // ---- NEW SET (id == 0) ----
                if (id <= 0)
                {
                    var allQ = _qRepo.GetAll(onlyActive: true)
                               ?? new List<CheckListQuestionBankDao>();

                    var header = new
                    {
                        SetId = 0,
                        SetName = string.Empty,
                        IsActive = true,
                        ChangeSummary = string.Empty,
                        VersionNo = 1
                    };

                    var questions = allQ
                        .Select((q, idx) => new
                        {
                            q.QuestionId,
                            q.QuestionTitle,
                            QuestionActive = q.IsActive,
                            InSet = false,          // not selected yet
                            IsActiveInSet = true,   // default
                            IsMandatory = false,
                            SortOrder = (idx + 1)   // just for info
                        })
                        .ToList();

                    return Json(new
                    {
                        success = true,
                        data = new { header, questions }
                    });
                }

                // ---- EXISTING SET (create new version) ----
                var resp = _service.GetByIdWithQuestions(id);
                if (!resp.Success)
                {
                    return Json(new
                    {
                        success = false,
                        message = resp.Message,
                        errors = resp.Errors
                    });
                }

                var successResp = resp as SuccessResponse<CheckListSetDao>;
                var set = successResp?.Data;
                if (set == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Checklist set not found."
                    });
                }

                // 1) Load full question bank (include inactive to keep previously saved ones visible)
                var allQuestions = _qRepo.GetAll(onlyActive: false)
                                   ?? new List<CheckListQuestionBankDao>();

                // 2) Map existing set questions by QuestionId
                var existingMap = (set.Questions ?? new List<CheckListSetQuestionDao>())
                    .ToDictionary(q => q.QuestionId, q => q);

                // 3) Merge → shob question bank + inSet flag
                var questionDtos = allQuestions
                    .Select((q, idx) =>
                    {
                        existingMap.TryGetValue(q.QuestionId, out var inSetRow);

                        return new
                        {
                            q.QuestionId,
                            q.QuestionTitle,
                            QuestionActive = q.IsActive,
                            InSet = inSetRow != null,                    // already in old version?
                            IsActiveInSet = inSetRow?.IsActive ?? true, // keep old flag
                            IsMandatory = inSetRow?.IsMandatory ?? false,
                            SortOrder = inSetRow?.SortOrder ?? (idx + 1)  // old order or default
                        };
                    })
                    .OrderBy(x => x.SortOrder)
                    .ToList();

                var headerDto = new
                {
                    set.SetId,
                    set.SetName,
                    set.IsActive,
                    set.ChangeSummary,
                    set.VersionNo
                };

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        header = headerDto,
                        questions = questionDtos
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error while loading checklist set: " + ex.Message
                });
            }
        }


        #endregion
    }
}
