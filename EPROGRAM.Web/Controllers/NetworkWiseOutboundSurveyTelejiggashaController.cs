using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using EPROGRAM.BLL.Interfaces.NetworkWiseOutboundSurveyTelejiggasha;
using EPROGRAM.BLL.Services.NetworkWiseOutboundSurveyTelejiggasha;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.NetworkWiseOutboundSurveyTelejiggasha;
using EPROGRAM.DAO.Entities.NetworkWiseOutboundSurveyTelejiggasha;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class NetworkWiseOutboundSurveyTelejiggashaController : Controller
    {
        private readonly INetworkWiseOutboundSurveyTelejiggasha _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "NetworkWiseOutboundSurveyTelejiggasha";
        private const string MenuActionName = "NetworkWiseOutboundSurveyTelejiggashaList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public NetworkWiseOutboundSurveyTelejiggashaController()
        {
            _service = new NetworkWiseOutboundSurveyTelejiggashaService(new NetworkWiseOutboundSurveyTelejiggashaRepository());
        }

        private MenuPermission GetMenuPermission(int? loginUserId)
        {
            var permission = new MenuPermission();
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return permission;

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                var dt = db.GetDataTable(PermissionSpName, new List<SqlParameter>
                {
                    new SqlParameter("@LoginUserId", loginUserId.Value),
                    new SqlParameter("@ControllerName", MenuControllerName),
                    new SqlParameter("@ActionName", MenuActionName)
                });

                if (dt == null || dt.Rows.Count == 0)
                    return permission;

                var row = dt.Rows[0];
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
        public IActionResult Index() => View("NetworkWiseOutboundSurveyTelejiggashaList");

        [HttpGet]
        public IActionResult NetworkWiseOutboundSurveyTelejiggashaList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            return Json(_service.GetList());
        }

        [HttpGet]
        public IActionResult DownloadNetworkWiseOutboundSurveyTelejiggashaUploadFormat()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(NetworkWiseOutboundSurveyTelejiggashaList));
            }

            var headers = new[] { "Network", "Sample Size", "Objective Of Survey", "Findings", "Month", "Year" };
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("UploadFormat");
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            ws.Row(1).Style.Font.Bold = true;
            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "NetworkWiseOutboundSurveyTelejiggashaUploadFormat.xlsx");
        }

        [HttpPost]
        public JsonResult UploadNetworkWiseOutboundSurveyTelejiggashaExcel(IFormFile file)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            if (file == null || file.Length == 0)
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Please select an Excel file."));
            if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Only .xlsx file is supported."));

            try
            {
                using var stream = new MemoryStream();
                file.CopyTo(stream);
                stream.Position = 0;
                using var workbook = new XLWorkbook(stream);
                var ws = workbook.Worksheets.FirstOrDefault();
                if (ws == null)
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("No worksheet found in the Excel file."));

                var headerRow = ws.FirstRowUsed();
                if (headerRow == null)
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Excel file is empty."));

                var headerMap = BuildHeaderMap(headerRow);
                var requiredHeaders = new[] { "Network", "Sample Size", "Objective Of Survey", "Findings", "Month", "Year" };
                var missing = requiredHeaders.Where(x => !headerMap.ContainsKey(x)).ToList();
                if (missing.Count > 0)
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Missing required columns.", missing));

                var rows = new List<NetworkWiseOutboundSurveyTelejiggashaUploadRowDao>();
                foreach (var row in ws.RowsUsed().Skip(1))
                {
                    var model = new NetworkWiseOutboundSurveyTelejiggashaUploadRowDao
                    {
                        ProgramName = GetCellString(row, headerMap, "Network"),
                        SampleSize = GetCellString(row, headerMap, "Sample Size"),
                        ObjectiveOfSurvey = GetCellString(row, headerMap, "Objective Of Survey"),
                        Findings = GetCellString(row, headerMap, "Findings"),
                        MonthName = GetCellString(row, headerMap, "Month"),
                        Year = GetCellString(row, headerMap, "Year")
                    };

                    if (string.IsNullOrWhiteSpace(model.ProgramName)
                        && string.IsNullOrWhiteSpace(model.SampleSize)
                        && string.IsNullOrWhiteSpace(model.ObjectiveOfSurvey)
                        && string.IsNullOrWhiteSpace(model.Findings)
                        && string.IsNullOrWhiteSpace(model.MonthName)
                        && string.IsNullOrWhiteSpace(model.Year))
                        continue;

                    rows.Add(model);
                }

                return Json(EPROGRAM.Shared.Responses.Response.Ok(new { Items = rows, TotalCount = rows.Count }));
            }
            catch (Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to read Excel file.", new List<string> { ex.Message }));
            }
        }

        [HttpGet]
        public JsonResult GetNetworkLookup()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            return Json(_service.GetNetworkLookup());
        }

        [HttpGet]
        public JsonResult GetMonthLookup()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            return Json(_service.GetMonthLookup());
        }

        [HttpGet]
        public JsonResult GetYearLookup()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            return Json(_service.GetYearLookup());
        }

        [HttpPost]
        public JsonResult SaveNetworkWiseOutboundSurveyTelejiggashaExcel([FromBody] List<NetworkWiseOutboundSurveyTelejiggashaUploadRowDao> rows)
        {
            if (rows == null || rows.Count == 0)
                return Json(EPROGRAM.Shared.Responses.Response.Fail("No Network Wise Outbound Survey Telejiggasha rows to save."));

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            if (!permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            return Json(_service.SaveExcelUpload(rows, userId.Value));
        }

        [HttpPost]
        public JsonResult Update([FromBody] NetworkWiseOutboundSurveyTelejiggashaListRowDao model)
        {
            if (model == null || model.NetworkWiseOutboundSurveyId <= 0)
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Invalid data to update."));

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            if (!permission.CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });

            return Json(_service.Update(model, userId.Value));
        }

        private static Dictionary<string, int> BuildHeaderMap(IXLRow headerRow)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var cell in headerRow.CellsUsed())
            {
                var key = cell.GetString()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(key) && !map.ContainsKey(key))
                    map[key] = cell.Address.ColumnNumber;
            }
            return map;
        }

        private static string GetCellString(IXLRow row, Dictionary<string, int> headerMap, string header)
        {
            if (!headerMap.TryGetValue(header, out int colNo))
                return string.Empty;

            return row.Cell(colNo).GetString()?.Trim() ?? string.Empty;
        }
    }
}
