using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using EPROGRAM.BLL.Interfaces.TeleJiggasha;
using EPROGRAM.BLL.Services.TeleJiggasha;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Geo;
using EPROGRAM.DAL.Repositories.TeleJiggasha;
using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.DAO.Entities.TeleJiggasha;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class TeleJiggashaController : Controller
    {
        private readonly ITeleJiggasha _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "TeleJiggasha";
        private const string MenuActionName = "TeleJiggashaMasterList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public TeleJiggashaController()
        {
            _service = new TeleJiggashaService(new TeleJiggashaRepository());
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
                var dt = db.GetDataTable(
                    PermissionSpName,
                    new List<SqlParameter>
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
        public IActionResult Index()
        {
            return View("TeleJiggashaMasterList");
        }

        [HttpGet]
        public IActionResult TeleJiggashaMasterList()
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

            BaseResponse resp = _service.GetList();
            return Json(resp);
        }

        [HttpGet]
        public JsonResult GetGenderLookup()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            return Json(_service.GetGenderLookup());
        }

        [HttpGet]
        public JsonResult GetMaritalStatusLookup()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            return Json(_service.GetMaritalStatusLookup());
        }

        [HttpGet]
        public JsonResult GetThanaLookup()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            var items = new GeoThanaRepository()
                .GetAll()
                .Where(x => !string.IsNullOrWhiteSpace(x.ThanaName))
                .Select(x => FormatThanaDisplay(x.ThanaName, x.DistrictName))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x)
                .ToList();

            return Json(EPROGRAM.Shared.Responses.Response.Ok(items));
        }

        [HttpGet]
        public JsonResult ResolveGeoByThana(string? thanaName, string? district = null)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
                return Json(new { success = false, message = "You do not have permission." });

            var geoRows = new GeoThanaRepository().GetAll();
            var rawThanaName = ExtractThanaName(thanaName);
            var match = FindGeoMatch(geoRows, district ?? string.Empty, string.Empty, rawThanaName);

            return Json(EPROGRAM.Shared.Responses.Response.Ok(new
            {
                ThanaName = match != null ? FormatThanaDisplay(match.ThanaName, match.DistrictName) : (thanaName ?? string.Empty),
                DistrictName = match?.DistrictName ?? string.Empty,
                DivisionName = match?.DivisionName ?? string.Empty
            }));
        }

        [HttpGet]
        public IActionResult DownloadTeleJiggashaUploadFormat()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(TeleJiggashaMasterList));
            }

            var headers = new[]
            {
                "Date",
                "CellNo",
                "Counseler Name",
                "Counseler Gender",
                "Counseling Area",
                "Callers Sex",
                "Marital Status",
                "Main Question Asked"
            };

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("UploadFormat");
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            ws.Row(1).Style.Font.Bold = true;
            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(
                content,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "TeleJiggashaUploadFormat.xlsx");
        }

        [HttpPost]
        public JsonResult UploadTeleJiggashaExcel(IFormFile file)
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
                var requiredHeaders = new[]
                {
                    "Date",
                    "CellNo",
                    "Counseler Name",
                    "Counseler Gender",
                    "Counseling Area",
                    "Callers Sex",
                    "Marital Status",
                    "Main Question Asked"
                };

                var missing = requiredHeaders
                    .Where(h => !headerMap.ContainsKey(NormalizeHeader(h)))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (missing.Count > 0)
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Missing header(s): " + string.Join(", ", missing)));

                var rows = new List<TeleJiggashaUploadRowDao>();
                var lastRow = ws.LastRowUsed();
                if (lastRow == null)
                    return Json(EPROGRAM.Shared.Responses.Response.Ok(new { Items = rows, TotalCount = 0 }));

                for (int r = headerRow.RowNumber() + 1; r <= lastRow.RowNumber(); r++)
                {
                    var row = ws.Row(r);
                    if (IsRowEmpty(row, headerMap, requiredHeaders))
                        continue;

                    rows.Add(new TeleJiggashaUploadRowDao
                    {
                        Date = GetCellDate(row, headerMap, "Date"),
                        CallStatus = "Inbound",
                        MobileNo = GetCellString(row, headerMap, "CellNo"),
                        CounselorName = GetCellString(row, headerMap, "Counseler Name"),
                        CounselorGender = GetCellString(row, headerMap, "Counseler Gender"),
                        CounselingArea = GetCellString(row, headerMap, "Counseling Area"),
                        CallerSex = GetCellString(row, headerMap, "Callers Sex"),
                        MaritalStatus = GetCellString(row, headerMap, "Marital Status"),
                        MainQuestionAsked = GetCellString(row, headerMap, "Main Question Asked")
                    });
                }

                return Json(EPROGRAM.Shared.Responses.Response.Ok(new
                {
                    Items = rows,
                    TotalCount = rows.Count
                }));
            }
            catch (Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to read Excel file.", new List<string> { ex.Message }));
            }
        }

        [HttpPost]
        public JsonResult SaveTeleJiggashaExcel([FromBody] List<TeleJiggashaUploadRowDao> rows)
        {
            if (rows == null || rows.Count == 0)
                return Json(EPROGRAM.Shared.Responses.Response.Fail("No TeleJiggasha rows to save."));

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            if (!permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            foreach (var row in rows)
            {
                row.CallStatus = "Inbound";
                row.CallerName = string.Empty;
                row.CallerAgeGroup = string.Empty;
                row.CallerAge = string.Empty;
                row.District = string.Empty;
                row.Upazila = string.Empty;
                row.DivisionName = string.Empty;
                row.DistrictName = string.Empty;
                row.ThanaName = string.Empty;
                row.AcademicQualification = string.Empty;
                row.SourceOfShortCode = string.Empty;
                row.NumberOfChild = string.Empty;
                row.Occupation = string.Empty;
            }

            BaseResponse resp = _service.SaveExcelUpload(rows, userId.Value);
            return Json(resp);
        }

        private static Dictionary<string, int> BuildHeaderMap(IXLRow headerRow)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var cell in headerRow.CellsUsed())
            {
                var key = NormalizeHeader(cell.GetString());
                if (string.IsNullOrWhiteSpace(key) || map.ContainsKey(key))
                    continue;

                map[key] = cell.Address.ColumnNumber;
            }

            return map;
        }

        private static string NormalizeHeader(string header)
        {
            return (header ?? string.Empty).Trim().Replace(" ", string.Empty).ToLowerInvariant();
        }

        private static bool IsRowEmpty(IXLRow row, Dictionary<string, int> map, IEnumerable<string> headers)
        {
            foreach (var header in headers)
            {
                var key = NormalizeHeader(header);
                if (!map.TryGetValue(key, out var col)) continue;
                if (!row.Cell(col).IsEmpty()) return false;
            }
            return true;
        }

        private static string GetCellString(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out var col)) return string.Empty;
            return row.Cell(col).GetString().Trim();
        }

        private static DateTime? GetCellDate(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out var col)) return null;

            var cell = row.Cell(col);
            if (cell.IsEmpty()) return null;
            if (cell.TryGetValue<DateTime>(out var dateValue)) return dateValue;

            var raw = cell.GetString().Trim();
            if (string.IsNullOrWhiteSpace(raw)) return null;

            string[] formats =
            {
                "dd.MM.yy", "d.M.yy", "dd.MM.yyyy", "d.M.yyyy",
                "dd-MM-yy", "d-M-yy", "dd-MM-yyyy", "d-M-yyyy",
                "dd/MM/yy", "d/M/yy", "dd/MM/yyyy", "d/M/yyyy"
            };

            if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var exact))
                return exact;

            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
                return parsed;

            return null;
        }

        private static void ResolveGeoColumns(List<TeleJiggashaUploadRowDao> rows)
        {
            if (rows == null || rows.Count == 0)
                return;

            var geoRows = new GeoThanaRepository().GetAll();
            if (geoRows == null || geoRows.Count == 0)
                return;

            foreach (var row in rows)
            {
                var rawThanaName = ExtractThanaName(row.ThanaName);
                var match = FindGeoMatch(geoRows, row.District, row.Upazila, rawThanaName);
                row.ThanaName = match != null
                    ? FormatThanaDisplay(match.ThanaName, match.DistrictName)
                    : (!string.IsNullOrWhiteSpace(row.ThanaName) ? row.ThanaName : row.Upazila);
                row.DistrictName = match?.DistrictName ?? string.Empty;
                row.DivisionName = match?.DivisionName ?? string.Empty;
            }
        }

        private static GeoThanaDao? FindGeoMatch(List<GeoThanaDao> geoRows, string district, string upazila, string? thanaName = null)
        {
            var normalizedDistrict = NormalizeGeoText(district);
            var normalizedThana = NormalizeGeoText(ExtractThanaName(thanaName));
            var normalizedUpazila = NormalizeGeoText(upazila);
            var candidateName = !string.IsNullOrWhiteSpace(normalizedThana) ? normalizedThana : normalizedUpazila;

            if (string.IsNullOrWhiteSpace(candidateName))
                return null;

            var byDistrictAndThana = geoRows.FirstOrDefault(x =>
                NormalizeGeoText(x.ThanaName) == candidateName &&
                (!string.IsNullOrWhiteSpace(normalizedDistrict) && NormalizeGeoText(x.DistrictName) == normalizedDistrict));

            if (byDistrictAndThana != null)
                return byDistrictAndThana;

            var byThana = geoRows
                .Where(x => NormalizeGeoText(x.ThanaName) == candidateName)
                .ToList();

            if (byThana.Count == 1)
                return byThana[0];

            if (!string.IsNullOrWhiteSpace(normalizedDistrict))
                return byThana.FirstOrDefault(x => NormalizeGeoText(x.DistrictName) == normalizedDistrict);

            return null;
        }

        private static string ExtractThanaName(string? value)
        {
            var text = value?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var idx = text.IndexOf(" (", StringComparison.Ordinal);
            return idx > 0 ? text.Substring(0, idx).Trim() : text;
        }

        private static string FormatThanaDisplay(string? thanaName, string? districtName)
        {
            var thana = thanaName?.Trim() ?? string.Empty;
            var district = districtName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(thana))
                return string.Empty;

            return string.IsNullOrWhiteSpace(district) ? thana : $"{thana} ({district})";
        }

        private static string NormalizeGeoText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return new string(value
                .Trim()
                .ToLowerInvariant()
                .Where(char.IsLetterOrDigit)
                .ToArray());
        }
    }
}




