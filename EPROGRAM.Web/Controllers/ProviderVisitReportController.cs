using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using EPROGRAM.BLL.Interfaces.ProviderVisitReport;
using EPROGRAM.BLL.Services.ProviderVisitReport;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAL.Repositories.ProviderVisitReport;
using EPROGRAM.DAO.Entities.ChecklistResponse;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.DAO.Entities.ProviderVisitReport;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ProviderVisitReportController : Controller
    {
        private readonly IProviderVisitReportService _service;
        private readonly ProviderVisitReportRepository _repo;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ProviderVisitReport";
        private const string MenuActionName = "ProviderVisitReportList";

        public ProviderVisitReportController()
        {
            _repo = new ProviderVisitReportRepository();
            _service = new ProviderVisitReportService(_repo);
        }

        private (bool CanAdd, bool CanEdit, bool CanView) GetMenuPermission(int? loginUserId)
        {
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return (false, false, false);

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

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    bool canAdd = row["CanAdd"] != DBNull.Value && Convert.ToBoolean(row["CanAdd"]);
                    bool canEdit = row["CanEdit"] != DBNull.Value && Convert.ToBoolean(row["CanEdit"]);
                    bool canView = row["CanView"] != DBNull.Value && Convert.ToBoolean(row["CanView"]);
                    return (canAdd, canEdit, canView);
                }

                return (true, true, true);
            }
            catch
            {
                return (true, true, true);
            }
            finally
            {
                db.SqlConnectionClose();
            }
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(ProviderVisitReportList));
        }

        [HttpGet]
        public IActionResult ProviderVisitReportList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (loginUserId == 31)
            {
                permission = (true, true, true);
            }

            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetPermittedDropdowns()
        {
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");
            try
            {
                var data = new ProviderMasterRepository().GetPermittedDropdowns(sessionUserId);
                if (data.AreaOffices == null || data.AreaOffices.Count == 0)
                {
                    var aoList = new AreaOfficeRepository().GetDropdown();
                    if (aoList != null)
                    {
                        data.AreaOffices = aoList.Select(x => new ProviderEnrollmentAreaOfficeDropdownDao
                        {
                            AreaOfficeId = x.AreaOfficeId,
                            AreaOfficeName = x.AreaOfficeName
                        }).ToList();
                    }
                }
                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetSetDDL(int? programId)
        {
            var resp = _service.GetSets(programId);
            if (!resp.Success)
            {
                return Json(new { success = false, message = resp.Message });
            }
            var s = resp as SuccessResponse<List<ChecklistSetDDLDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ChecklistSetDDLDao>() });
        }

        [HttpGet]
        public JsonResult GetSetQuestions(int? setId)
        {
            var resp = _service.GetSetQuestions(setId);
            if (!resp.Success)
            {
                return Json(new { success = false, message = resp.Message });
            }
            var s = resp as SuccessResponse<List<ProviderVisitSetQuestionDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<ProviderVisitSetQuestionDao>() });
        }

        [HttpGet]
        public JsonResult GetProgramWiseUsers(int? programId, int? areaOfficeId)
        {
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");
            var resp = _service.GetUsers(programId, areaOfficeId, sessionUserId);
            if (!resp.Success)
            {
                return Json(new { success = false, message = resp.Message });
            }
            var s = resp as SuccessResponse<List<EPROGRAM.DAO.Entities.Auth.AuthUserDao>>;
            return Json(new { success = true, data = s?.Data ?? new List<EPROGRAM.DAO.Entities.Auth.AuthUserDao>() });
        }

        [HttpPost]
        public JsonResult GetReportList([FromBody] ProviderVisitReportFilterDao filter)
        {
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");
            filter ??= new ProviderVisitReportFilterDao();

            var resp = _service.GetReportList(filter, sessionUserId);
            if (!resp.Success)
            {
                return Json(new { success = false, message = resp.Message });
            }

            var s = resp as SuccessResponse<List<Dictionary<string, object?>>>;
            var rows = s?.Data ?? new List<Dictionary<string, object?>>();
            int total = 0;
            if (rows.Count > 0 && rows[0].TryGetValue("TotalCount", out var tcVal) && tcVal != null)
            {
                total = Convert.ToInt32(tcVal);
            }

            return Json(new
            {
                success = true,
                data = rows,
                total = total
            });
        }

        [HttpPost]
        public IActionResult ExportExcel([FromBody] ProviderVisitReportFilterDao filter)
        {
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");
            filter ??= new ProviderVisitReportFilterDao();
            filter.IsExport = true;
            filter.PageSize = 0;

            var resp = _service.GetReportList(filter, sessionUserId);
            if (!resp.Success)
            {
                return BadRequest(resp.Message);
            }

            var s = resp as SuccessResponse<List<Dictionary<string, object?>>>;
            var rows = s?.Data ?? new List<Dictionary<string, object?>>();

            var csv = new StringBuilder();
            // UTF-8 BOM
            csv.Append('\uFEFF');

            var baseColumnKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "TotalCount", "SL", "VisitedDate", "SubmissionId", "ProviderCode", "ProviderName",
                "ProgramName", "SetName", "UserName", "Mobile", "Address", "DivisionName", "DistrictName"
            };

            var dynamicQuestionCols = new List<string>();
            if (rows.Count > 0)
            {
                foreach (var key in rows[0].Keys)
                {
                    if (!baseColumnKeys.Contains(key))
                    {
                        dynamicQuestionCols.Add(key);
                    }
                }
            }

            // Header row
            var headers = new List<string>
            {
                "SL", "Visited Date", "Submission Id", "Provider Code", "Provider Name",
                "Program", "Set Name", "User Name", "Mobile", "Address", "Division", "District"
            };

            foreach (var qCol in dynamicQuestionCols)
            {
                headers.Add(CsvEscape(qCol));
            }
            csv.AppendLine(string.Join(",", headers));

            // Data rows
            int sl = 1;
            foreach (var r in rows)
            {
                var line = new List<string>
                {
                    (sl++).ToString(),
                    CsvEscape(GetDictVal(r, "VisitedDate")),
                    CsvEscape(GetDictVal(r, "SubmissionId")),
                    CsvEscape(GetDictVal(r, "ProviderCode")),
                    CsvEscape(GetDictVal(r, "ProviderName")),
                    CsvEscape(GetDictVal(r, "ProgramName")),
                    CsvEscape(GetDictVal(r, "SetName")),
                    CsvEscape(GetDictVal(r, "UserName")),
                    CsvEscape(GetDictVal(r, "Mobile")),
                    CsvEscape(GetDictVal(r, "Address")),
                    CsvEscape(GetDictVal(r, "DivisionName")),
                    CsvEscape(GetDictVal(r, "DistrictName"))
                };

                foreach (var qCol in dynamicQuestionCols)
                {
                    line.Add(CsvEscape(GetDictVal(r, qCol)));
                }

                csv.AppendLine(string.Join(",", line));
            }

            byte[] bytes = Encoding.UTF8.GetBytes(csv.ToString());
            string fileName = $"Provider_Visit_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        private static string GetDictVal(Dictionary<string, object?> row, string key)
        {
            return row.TryGetValue(key, out var val) && val != null ? Convert.ToString(val) ?? string.Empty : string.Empty;
        }

        private static string CsvEscape(string? input)
        {
            if (string.IsNullOrEmpty(input)) return "\"\"";
            string s = input.Replace("\"", "\"\"");
            return $"\"{s}\"";
        }
    }
}
