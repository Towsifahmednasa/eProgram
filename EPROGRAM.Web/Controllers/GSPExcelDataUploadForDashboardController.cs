using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using EPROGRAM.BLL.Interfaces.GSPExcelDataUploadForDashboard;
using EPROGRAM.BLL.Services.GSPExcelDataUploadForDashboard;
using EPROGRAM.DAL.Repositories.GSPExcelDataUploadForDashboard;
using EPROGRAM.DAO.Entities.GSPExcelDataUploadForDashboard;
using ApiResponse = EPROGRAM.Shared.Responses.Response;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class GSPExcelDataUploadForDashboardController : Controller
    {
        private readonly IGSPExcelDataUploadForDashboardService _service;

        public GSPExcelDataUploadForDashboardController()
        {
            _service = new GSPExcelDataUploadForDashboardService(new GSPExcelDataUploadForDashboardRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("GSPExcelDataUploadForDashboardList");
        }

        [HttpGet]
        public IActionResult GSPExcelDataUploadForDashboardList()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetList()
        {
            return Json(_service.GetList());
        }

        [HttpGet]
        public IActionResult DownloadGSPExcelDataUploadForDashboardFormat()
        {
            var headers = new[]
            {
                "PROJECT",
                "Reporting Month",
                "Total Provider",
                "Tuberculosis",
                "Pregnancy",
                "GMP",
                "LAPM Referred"
            };

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("UploadFormat");
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            ws.Row(1).Style.Font.Bold = true;
            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "GSPExcelDataUploadForDashboardFormat.xlsx");
        }

        [HttpPost]
        public JsonResult UploadGSPExcelDataUploadForDashboardExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Json(ApiResponse.Fail("Please select an Excel file."));

            if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                return Json(ApiResponse.Fail("Only .xlsx file is supported."));

            try
            {
                using var stream = new MemoryStream();
                file.CopyTo(stream);
                stream.Position = 0;

                using var workbook = new XLWorkbook(stream);
                var ws = workbook.Worksheets.FirstOrDefault();
                if (ws == null)
                    return Json(ApiResponse.Fail("No worksheet found in the Excel file."));

                var headerRow = ws.FirstRowUsed();
                if (headerRow == null)
                    return Json(ApiResponse.Fail("Excel file is empty."));

                var headerMap = BuildHeaderMap(headerRow);
                var requiredHeaders = new[]
                {
                    "PROJECT",
                    "Reporting Month",
                    "Total Provider",
                    "Tuberculosis",
                    "Pregnancy",
                    "GMP",
                    "LAPM Referred"
                };

                var missing = requiredHeaders
                    .Where(h => !headerMap.ContainsKey(NormalizeHeader(h)))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (missing.Count > 0)
                    return Json(ApiResponse.Fail("Missing header(s): " + string.Join(", ", missing)));

                var rows = new List<GSPExcelDataUploadForDashboardUploadRowDao>();
                var errors = new List<string>();
                var lastRow = ws.LastRowUsed();

                if (lastRow == null)
                    return Json(ApiResponse.Ok(new { Items = rows, TotalCount = 0 }));

                for (int r = headerRow.RowNumber() + 1; r <= lastRow.RowNumber(); r++)
                {
                    var row = ws.Row(r);
                    if (IsRowEmpty(row, headerMap, requiredHeaders))
                        continue;

                    try
                    {
                        rows.Add(new GSPExcelDataUploadForDashboardUploadRowDao
                        {
                            ProjectName = GetCellString(row, headerMap, "PROJECT"),
                            ReportingMonth = GetCellDate(row, headerMap, "Reporting Month"),
                            TotalProvider = GetCellDecimal(row, headerMap, "Total Provider"),
                            Tuberculosis = GetCellDecimal(row, headerMap, "Tuberculosis"),
                            Pregnancy = GetCellDecimal(row, headerMap, "Pregnancy"),
                            GMP = GetCellDecimal(row, headerMap, "GMP"),
                            LAPMReferred = GetCellDecimal(row, headerMap, "LAPM Referred")
                        });
                    }
                    catch (FormatException ex)
                    {
                        errors.Add("Row " + r + ": " + ex.Message);
                    }
                }

                if (errors.Count > 0)
                    return Json(ApiResponse.Fail("Failed to parse one or more rows.", errors));

                return Json(ApiResponse.Ok(new
                {
                    Items = rows,
                    TotalCount = rows.Count
                }));
            }
            catch (Exception ex)
            {
                return Json(ApiResponse.Fail("Failed to read Excel file.", new List<string> { ex.Message }));
            }
        }

        [HttpPost]
        public JsonResult SaveGSPExcelDataUploadForDashboardExcel([FromBody] List<GSPExcelDataUploadForDashboardUploadRowDao> rows)
        {
            if (rows == null || rows.Count == 0)
                return Json(ApiResponse.Fail("No rows found to save."));

            int? userId = HttpContext.Session.GetInt32("UserId");
            return Json(_service.SaveExcelUpload(rows, userId));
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
                if (!map.TryGetValue(key, out int col))
                    continue;
                if (!row.Cell(col).IsEmpty())
                    return false;
            }

            return true;
        }

        private static string GetCellString(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out int col))
                return string.Empty;

            return row.Cell(col).GetString().Trim();
        }

        private static DateTime? GetCellDate(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out int col))
                return null;

            var cell = row.Cell(col);
            if (cell.IsEmpty())
                return null;

            if (cell.TryGetValue<DateTime>(out var dateValue))
                return dateValue;

            var raw = cell.GetString().Trim();
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            string[] formats =
            {
                "MMM-yyyy", "MMMM-yyyy", "MMM yyyy", "MMMM yyyy",
                "MM-yyyy", "M-yyyy", "MM/yyyy", "M/yyyy",
                "dd-MM-yyyy", "d-M-yyyy", "dd/MM/yyyy", "d/M/yyyy",
                "yyyy-MM-dd"
            };

            if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var exact))
                return exact;

            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
                return parsed;

            throw new FormatException("Invalid Reporting Month.");
        }

        private static decimal? GetCellDecimal(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out int col))
                return null;

            var cell = row.Cell(col);
            if (cell.IsEmpty())
                return null;

            if (cell.TryGetValue<decimal>(out var decimalValue))
                return decimalValue;

            var raw = cell.GetString().Trim().Replace(",", string.Empty);
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
                return parsed;

            throw new FormatException("Invalid numeric value for " + header + ".");
        }
    }
}
