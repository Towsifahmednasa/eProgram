using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using EPROGRAM.BLL.Interfaces.GMPMonthlySummaryUpload;
using EPROGRAM.BLL.Services.GMPMonthlySummaryUpload;
using EPROGRAM.DAL.Repositories.GMPMonthlySummaryUpload;
using EPROGRAM.DAO.Entities.GMPMonthlySummaryUpload;
using ApiResponse = EPROGRAM.Shared.Responses.Response;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class GMPMonthlySummaryUploadController : Controller
    {
        private readonly IGMPMonthlySummaryUploadService _service;

        public GMPMonthlySummaryUploadController()
        {
            _service = new GMPMonthlySummaryUploadService(new GMPMonthlySummaryUploadRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("GMPMonthlySummaryUploadList");
        }

        [HttpGet]
        public IActionResult GMPMonthlySummaryUploadList()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetList()
        {
            return Json(_service.GetList());
        }

        [HttpGet]
        public IActionResult DownloadGMPMonthlySummaryFormat()
        {
            var headers = new[]
            {
                "Report Year",
                "Month Name",
                "Total GMP Services",
                "Total Malnourished"
            };

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("UploadFormat");
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            ws.Cell(2, 1).Value = DateTime.Now.Year;
            ws.Cell(2, 2).Value = DateTime.Now.ToString("MMMM", CultureInfo.InvariantCulture);
            ws.Cell(2, 3).Value = 0;
            ws.Cell(2, 4).Value = 0;

            ws.Row(1).Style.Font.Bold = true;
            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "GMPMonthlySummaryUploadFormat.xlsx");
        }

        [HttpPost]
        public JsonResult UploadGMPMonthlySummaryExcel(IFormFile file)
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
                    "Report Year",
                    "Month Name",
                    "Total GMP Services",
                    "Total Malnourished"
                };

                var missing = requiredHeaders
                    .Where(h => !headerMap.ContainsKey(NormalizeHeader(h)))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (missing.Count > 0)
                    return Json(ApiResponse.Fail("Missing header(s): " + string.Join(", ", missing)));

                var rows = new List<GMPMonthlySummaryUploadRowDao>();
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
                        rows.Add(new GMPMonthlySummaryUploadRowDao
                        {
                            ReportYear = GetCellInt(row, headerMap, "Report Year"),
                            MonthName = GetCellMonthName(row, headerMap, "Month Name"),
                            TotalGMPServices = GetCellInt(row, headerMap, "Total GMP Services"),
                            TotalMalnourished = GetCellInt(row, headerMap, "Total Malnourished")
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
        public JsonResult SaveGMPMonthlySummaryExcel([FromBody] List<GMPMonthlySummaryUploadRowDao> rows)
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

        private static int? GetCellInt(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out int col))
                return null;

            var cell = row.Cell(col);
            if (cell.IsEmpty())
                return null;

            if (cell.TryGetValue<int>(out var intValue))
                return intValue;

            if (cell.TryGetValue<decimal>(out var decimalValue) && decimalValue % 1 == 0)
                return Convert.ToInt32(decimalValue);

            var raw = cell.GetString().Trim().Replace(",", string.Empty);
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
                return parsed;

            throw new FormatException("Invalid numeric value for " + header + ".");
        }

        private static string GetCellMonthName(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out int col))
                return string.Empty;

            var cell = row.Cell(col);
            if (cell.IsEmpty())
                return string.Empty;

            if (cell.TryGetValue<int>(out var intValue))
                return intValue >= 1 && intValue <= 12
                    ? CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(intValue)
                    : throw new FormatException("Invalid Month Name.");

            if (cell.TryGetValue<DateTime>(out var dateValue))
                return dateValue.ToString("MMMM", CultureInfo.InvariantCulture);

            var raw = cell.GetString().Trim();
            if (string.IsNullOrWhiteSpace(raw))
                return string.Empty;

            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
                return parsed >= 1 && parsed <= 12
                    ? CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(parsed)
                    : throw new FormatException("Invalid Month Name.");

            string[] formats = { "MMM", "MMMM" };
            if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var monthDate))
                return monthDate.ToString("MMMM", CultureInfo.InvariantCulture);

            throw new FormatException("Invalid Month Name.");
        }
    }
}
