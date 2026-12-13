using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using EPROGRAM.BLL.Interfaces.CounselingAreaTelejiggasha;
using EPROGRAM.BLL.Services.CounselingAreaTelejiggasha;
using EPROGRAM.DAL.Repositories.CounselingAreaTelejiggasha;
using EPROGRAM.DAO.Entities.CounselingAreaTelejiggasha;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class CounselingAreaTelejiggashaController : Controller
    {
        private readonly ICounselingAreaTelejiggasha _service;

        public CounselingAreaTelejiggashaController()
        {
            _service = new CounselingAreaTelejiggashaService(new CounselingAreaTelejiggashaRepository());
        }

        [HttpGet]
        public IActionResult Index() => View("CounselingAreaTelejiggashaList");

        [HttpGet]
        public IActionResult CounselingAreaTelejiggashaList()
        {
            ViewBag.CanAdd = true;
            ViewBag.CanView = true;
            return View();
        }

        [HttpGet]
        public JsonResult GetList()
        {
            return Json(_service.GetList());
        }

        [HttpGet]
        public JsonResult GetCounselingAreaLookup()
        {
            return Json(_service.GetCounselingAreaLookup());
        }

        [HttpGet]
        public JsonResult GetMonthLookup()
        {
            return Json(_service.GetMonthLookup());
        }

        [HttpGet]
        public JsonResult GetYearLookup()
        {
            return Json(_service.GetYearLookup());
        }

        [HttpGet]
        public IActionResult DownloadCounselingAreaTelejiggashaUploadFormat()
        {
            var headers = new[] { "Year", "Month", "Counseling Area", "Count" };
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("UploadFormat");
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            ws.Row(1).Style.Font.Bold = true;
            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CounselingAreaTelejiggashaUploadFormat.xlsx");
        }

        [HttpPost]
        public JsonResult UploadCounselingAreaTelejiggashaExcel(IFormFile file)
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
                var requiredHeaders = new[] { "Year", "Month", "Counseling Area", "Count" };
                var missing = requiredHeaders.Where(x => !headerMap.ContainsKey(x)).ToList();
                if (missing.Count > 0)
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Missing required columns.", missing));

                var rows = new List<CounselingAreaTelejiggashaUploadRowDao>();
                foreach (var row in ws.RowsUsed().Skip(1))
                {
                    var model = new CounselingAreaTelejiggashaUploadRowDao
                    {
                        Year = GetCellString(row, headerMap, "Year"),
                        MonthName = GetCellString(row, headerMap, "Month"),
                        CounselingArea = GetCellString(row, headerMap, "Counseling Area"),
                        CounselingCount = GetCellString(row, headerMap, "Count")
                    };

                    if (string.IsNullOrWhiteSpace(model.Year) &&
                        string.IsNullOrWhiteSpace(model.MonthName) &&
                        string.IsNullOrWhiteSpace(model.CounselingArea) &&
                        string.IsNullOrWhiteSpace(model.CounselingCount))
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

        [HttpPost]
        public JsonResult SaveCounselingAreaTelejiggashaExcel([FromBody] List<CounselingAreaTelejiggashaUploadRowDao> rows)
        {
            if (rows == null || rows.Count == 0)
                return Json(EPROGRAM.Shared.Responses.Response.Fail("No Counseling Area Telejiggasha rows to save."));

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            return Json(_service.SaveExcelUpload(rows, userId.Value));
        }

        [HttpPost]
        public JsonResult UpdateCounselingAreaTelejiggasha([FromBody] CounselingAreaTelejiggashaUpdateRowDao row)
        {
            if (row == null || row.CounselingAreaTelejiggashaId <= 0)
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Invalid Counseling Area Telejiggasha row."));

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            return Json(_service.Update(row, userId.Value));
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
