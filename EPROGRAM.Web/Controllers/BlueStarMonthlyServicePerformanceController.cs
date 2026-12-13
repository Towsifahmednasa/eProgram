using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using EPROGRAM.BLL.Interfaces.BlueStarMonthlyServicePerformance;
using EPROGRAM.BLL.Services.BlueStarMonthlyServicePerformance;
using EPROGRAM.DAL.Repositories.BlueStarMonthlyServicePerformance;
using EPROGRAM.DAO.Entities.BlueStarMonthlyServicePerformance;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class BlueStarMonthlyServicePerformanceController : Controller
    {
        private readonly IBlueStarMonthlyServicePerformanceService _service;

        public BlueStarMonthlyServicePerformanceController()
        {
            _service = new BlueStarMonthlyServicePerformanceService(new BlueStarMonthlyServicePerformanceRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("BlueStarMonthlyServicePerformanceList");
        }

        [HttpGet]
        public IActionResult BlueStarMonthlyServicePerformanceList()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetList()
        {
            return Json(_service.GetList());
        }

        [HttpGet]
        public JsonResult GetProgramCodeLookup()
        {
            return Json(_service.GetProgramCodeLookup());
        }

        [HttpGet]
        public IActionResult DownloadBlueStarMonthlyServicePerformanceUploadFormat()
        {
            var headers = new[]
            {
                "Program Code",
                "Date",
                "Quantity",
                "Service Name"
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
                "BlueStarMonthlyServicePerformanceUploadFormat.xlsx");
        }

        [HttpPost]
        public JsonResult UploadBlueStarMonthlyServicePerformanceExcel(IFormFile file)
        {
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
                    "Program Code",
                    "Date",
                    "Quantity",
                    "Service Name"
                };

                var missing = requiredHeaders
                    .Where(h => !headerMap.ContainsKey(NormalizeHeader(h)))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (missing.Count > 0)
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Missing header(s): " + string.Join(", ", missing)));

                var rows = new List<BlueStarMonthlyServicePerformanceUploadRowDao>();
                var lastRow = ws.LastRowUsed();
                if (lastRow == null)
                    return Json(EPROGRAM.Shared.Responses.Response.Ok(new { Items = rows, TotalCount = 0 }));

                for (int r = headerRow.RowNumber() + 1; r <= lastRow.RowNumber(); r++)
                {
                    var row = ws.Row(r);
                    if (IsRowEmpty(row, headerMap, requiredHeaders))
                        continue;

                    rows.Add(new BlueStarMonthlyServicePerformanceUploadRowDao
                    {
                        ProgramCode = GetCellString(row, headerMap, "Program Code"),
                        Date = GetCellDate(row, headerMap, "Date"),
                        Quantity = GetCellString(row, headerMap, "Quantity"),
                        ServiceName = GetCellString(row, headerMap, "Service Name")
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
        public JsonResult SaveBlueStarMonthlyServicePerformanceExcel([FromBody] List<BlueStarMonthlyServicePerformanceUploadRowDao> rows)
        {
            if (rows == null || rows.Count == 0)
                return Json(EPROGRAM.Shared.Responses.Response.Fail("No rows found to save."));

            var lookupResp = _service.GetProgramCodeLookup();
            var lookupData = lookupResp is SuccessResponse<List<string>> successResponse
                ? successResponse.Data
                : new List<string>();
            var validCodes = (lookupData ?? new List<string>())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var invalidRows = rows
                .Select((row, index) => new { Row = row, Index = index })
                .Where(x => string.IsNullOrWhiteSpace(x.Row.ProgramCode) || !validCodes.Contains(x.Row.ProgramCode.Trim(), StringComparer.OrdinalIgnoreCase))
                .Select(x => "Row " + (x.Index + 2) + " has invalid Program Code.")
                .ToList();

            if (invalidRows.Count > 0)
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Invalid Program Code found.", invalidRows));

            return Json(_service.SaveExcelUpload(rows));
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
                if (!map.TryGetValue(key, out var col))
                    continue;
                if (!row.Cell(col).IsEmpty())
                    return false;
            }

            return true;
        }

        private static string GetCellString(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out var col))
                return string.Empty;

            return row.Cell(col).GetString().Trim();
        }

        private static DateTime? GetCellDate(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out var col))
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
                "dd.MM.yy", "d.M.yy", "dd.MM.yyyy", "d.M.yyyy",
                "dd-MM-yy", "d-M-yy", "dd-MM-yyyy", "d-M-yyyy",
                "dd/MM/yy", "d/M/yy", "dd/MM/yyyy", "d/M/yyyy",
                "M/d/yyyy", "MM/dd/yyyy", "yyyy-MM-dd"
            };

            if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var exact))
                return exact;

            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
                return parsed;

            return null;
        }
    }
}
