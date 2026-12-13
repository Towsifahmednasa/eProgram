using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.BLL.Interfaces.EdmsReport;
using EPROGRAM.BLL.Services.EdmsReport;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.EdmsReport;
using EPROGRAM.DAO.Entities.EdmsReport;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EdmsSummaryReportController : Controller
    {
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "EdmsSummaryReport";
        private const string MenuActionName = "EdmsSummaryReportList";
        private readonly IEdmsSummaryReport _service;

        public EdmsSummaryReportController()
        {
            _service = new EdmsSummaryReportService(new EdmsSummaryReportRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(EdmsSummaryReportList));
        }

        [HttpGet]
        public IActionResult EdmsSummaryReportList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetList(
            DateTime? fromDate,
            DateTime? toDate,
            string? division,
            string? district,
            string? thana,
            int? programId,
            string? programOfficerId,
            string? reportType,
            string? searchText,
            int pageNumber = 1,
            int pageSize = 10,
            bool isExport = false)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            if (!GetMenuPermission(loginUserId).CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            var filter = new EdmsReportFilterDao
            {
                FromDate = fromDate,
                ToDate = toDate,
                Division = division ?? string.Empty,
                District = district ?? string.Empty,
                Thana = thana ?? string.Empty,
                ProgramId = programId,
                ProgramOfficerId = programOfficerId ?? string.Empty,
                ReportType = reportType ?? "ProviderList",
                SearchText = searchText ?? string.Empty,
                PageNumber = pageNumber,
                PageSize = pageSize,
                IsExport = isExport
            };

            if (string.Equals(filter.ReportType, "ProviderList", StringComparison.OrdinalIgnoreCase))
            {
                return Json(_service.GetDetailsReport(filter, loginUserId));
            }
            else if (string.Equals(filter.ReportType, "Details", StringComparison.OrdinalIgnoreCase))
            {
                return Json(_service.GetSummaryReport(filter));
            }
            else
            {
                return Json(_service.GetProviderSummaryReport(filter, loginUserId));
            }
        }

        [HttpGet]
        public JsonResult GetDivisions()
        {
            return Json(_service.GetDivisions());
        }

        [HttpGet]
        public JsonResult GetDistricts(string? division)
        {
            return Json(_service.GetDistricts(division));
        }

        [HttpGet]
        public JsonResult GetThanas(string? district)
        {
            return Json(_service.GetThanas(district));
        }

        [HttpGet]
        public JsonResult GetPrograms()
        {
            return Json(_service.GetPrograms());
        }

        [HttpGet]
        public JsonResult GetProgramOfficers()
        {
            return Json(_service.GetProgramOfficers());
        }

        /// <summary>Temporary debug endpoint — check API + DB response</summary>
        [HttpGet]
        public JsonResult Debug()
        {
            try
            {
                int? loginUserId = HttpContext.Session.GetInt32("UserId");
                var filter = new EdmsReportFilterDao
                {
                    ReportType = "Summary",
                    PageNumber = 1,
                    PageSize = 5
                };
                var summaryResult = _service.GetSummaryReport(filter);
                var divResult = _service.GetDivisions();

                return Json(new
                {
                    sessionUserId = loginUserId,
                    summaryResult = summaryResult,
                    divisionResult = divResult
                });
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message, stack = ex.StackTrace });
            }
        }

        private sealed class MenuPermission
        {
            public bool CanView { get; set; } = true;
        }

        private static MenuPermission GetMenuPermission(int? loginUserId)
        {
            var permission = new MenuPermission { CanView = true };
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                permission.CanView = false;
                return permission;
            }

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                DataTable? table = db.GetDataTable(
                    PermissionSpName,
                    new List<SqlParameter>
                    {
                        new SqlParameter("@LoginUserId", SqlDbType.Int) { Value = loginUserId.Value },
                        new SqlParameter("@ControllerName", SqlDbType.NVarChar, 100) { Value = MenuControllerName },
                        new SqlParameter("@ActionName", SqlDbType.NVarChar, 100) { Value = MenuActionName }
                    });

                if (table != null && table.Rows.Count > 0 && table.Columns.Contains("CanView") && table.Rows[0]["CanView"] != DBNull.Value)
                {
                    permission.CanView = Convert.ToBoolean(table.Rows[0]["CanView"]);
                }
                else
                {
                    permission.CanView = true;
                }

                return permission;
            }
            catch
            {
                permission.CanView = true;
                return permission;
            }
            finally
            {
                db.SqlConnectionClose();
            }
        }
    }
}
