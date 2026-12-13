using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.BLL.Services.Provider;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Geo;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ProviderController : Controller
    {
        private readonly IProviderMasterService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "Provider";
        private const string MenuActionName = "ProviderMasterList";
        private static readonly HttpClient _externalOutletHttpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public ProviderController()
        {
            _service = new ProviderMasterService(new ProviderMasterRepository());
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

        // /Provider -> default list
        [HttpGet]
        public IActionResult Index()
        {
            return View("ProviderMasterList"); // will open Views/Provider/ProviderMasterList.cshtml
        }

        // /Provider/ProviderMasterList
        [HttpGet]
        public IActionResult ProviderMasterList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View(); // will open Views/Provider/ProviderMasterList.cshtml
        }

        [HttpGet]
        public IActionResult ProviderMasterUpdate(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have edit permission.";
                return RedirectToAction(nameof(ProviderMasterList));
            }

            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;

            if (!id.HasValue || id.Value <= 0)
            {
                TempData["ErrorMessage"] = "Invalid provider id.";
                return RedirectToAction(nameof(ProviderMasterList));
            }

            var resp = _service.GetById(id.Value) as SuccessResponse<ProviderMasterListDao>;
            if (resp?.Data == null)
            {
                TempData["ErrorMessage"] = "Provider not found.";
                return RedirectToAction(nameof(ProviderMasterList));
            }

            return View(resp.Data);
        }

        [HttpPost]
        public JsonResult UpdateProviderMaster([FromBody] ProviderMasterUpdateDao model)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanEdit)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("You do not have edit permission."));
            }

            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Session expired. Please login again."));
            }

            if (model == null || model.ProviderId <= 0)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Invalid provider data."));
            }

            try
            {
                model.ProviderName = (model.ProviderName ?? string.Empty).Trim();
                model.MobileNo = (model.MobileNo ?? string.Empty).Trim();
                model.PresentAddress = (model.PresentAddress ?? string.Empty).Trim();
                model.TradeLicense = (model.TradeLicense ?? string.Empty).Trim();
                model.NID = (model.NID ?? string.Empty).Trim();
                model.FocalPersonName = (model.FocalPersonName ?? string.Empty).Trim();
                model.FocalPersonMobileNo = (model.FocalPersonMobileNo ?? string.Empty).Trim();
                model.InstituteNGOAddress = (model.InstituteNGOAddress ?? string.Empty).Trim();
                model.InstituteFocalPersonName = (model.InstituteFocalPersonName ?? string.Empty).Trim();
                model.InstituteFocalPersonMobileNo = (model.InstituteFocalPersonMobileNo ?? string.Empty).Trim();
                model.Gender = (model.Gender ?? string.Empty).Trim();
                model.Email = (model.Email ?? string.Empty).Trim();
                model.MaritalStatus = (model.MaritalStatus ?? string.Empty).Trim();
                model.UnionName = (model.UnionName ?? string.Empty).Trim();
                model.UCC = (model.UCC ?? string.Empty).Trim();
                model.Outlet = (model.Outlet ?? string.Empty).Trim();
                model.WardOrMarket = (model.WardOrMarket ?? string.Empty).Trim();
                model.Remarks = (model.Remarks ?? string.Empty).Trim();
                model.DoctorTypeText = (model.DoctorTypeText ?? string.Empty).Trim();
                model.AcademicQualificationName = (model.AcademicQualificationName ?? string.Empty).Trim();
                model.ProfessionalQualificationName = (model.ProfessionalQualificationName ?? string.Empty).Trim();
                model.ThanaName = (model.ThanaName ?? string.Empty).Trim();

                if (string.IsNullOrWhiteSpace(model.ProviderName))
                {
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Provider Name is required."));
                }

                if (string.IsNullOrWhiteSpace(model.AcademicQualificationName))
                    model.AcademicQualificationId = null;
                else
                    model.AcademicQualificationId = ResolveAcademicQualificationId(model.AcademicQualificationName, model.AcademicQualificationId);

                if (string.IsNullOrWhiteSpace(model.ProfessionalQualificationName))
                    model.ProfessionalQualificationId = null;
                else
                    model.ProfessionalQualificationId = ResolveProfessionalQualificationId(model.ProfessionalQualificationName, model.ProfessionalQualificationId);

                if (string.IsNullOrWhiteSpace(model.ThanaName))
                    model.ThanaId = null;
                else
                    model.ThanaId = ResolveThanaId(model.ThanaName, model.ThanaId);

                if (!model.DoctorTypeId.HasValue && string.IsNullOrWhiteSpace(model.DoctorTypeText))
                    model.DoctorTypeId = null;
                else if (!model.DoctorTypeId.HasValue && int.TryParse(model.DoctorTypeText, out int doctorTypeId))
                    model.DoctorTypeId = doctorTypeId;

                BaseResponse resp = _service.UpdateProviderMaster(model, loginUserId.Value);
                return Json(resp);
            }
            catch (Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to update provider.", new List<string> { ex.Message }));
            }
        }

        // ? API for list page
        [HttpGet]
        public JsonResult GetList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            bool? isActive,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int pageNo = 1,
            int pageSize = 10,
            bool isExport = false,
            string? searchText = null,
            DateTime? approvalFromDate = null,
            DateTime? approvalToDate = null)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView)
            {
                return Json(new { success = false, message = "You do not have view permission." });
            }

            BaseResponse resp = _service.GetList(
                programId,
                thanaId,
                districtId,
                divisionId,
                fromDate,
                toDate,
                isActive,
                userId,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                loginUserId,
                pageNo,
                pageSize,
                isExport,
                searchText,
                approvalFromDate,
                approvalToDate);

            // ? return the response directly (SuccessResponse<T> will include Data)
            return Json(resp);
        }

        private int? ResolveAcademicQualificationId(string qualificationName, int? fallbackId)
        {
            var repo = new AcademicQualificationRepository();
            var item = repo.GetAll(true)
                .FirstOrDefault(x => string.Equals(x.QualificationName?.Trim(), qualificationName, StringComparison.OrdinalIgnoreCase));

            return item?.QualificationId ?? fallbackId;
        }

        private int? ResolveProfessionalQualificationId(string qualificationName, int? fallbackId)
        {
            var repo = new ProfessionalQualificationRepository();
            var item = repo.GetAll(true)
                .FirstOrDefault(x => string.Equals(x.QualificationName?.Trim(), qualificationName, StringComparison.OrdinalIgnoreCase));

            return item?.QualificationId ?? fallbackId;
        }

        private static string ReadJsonPropertyAsString(JsonElement element, string propertyName)
        {
            if (!element.TryGetProperty(propertyName, out var prop))
                return string.Empty;

            return prop.ValueKind switch
            {
                JsonValueKind.String => (prop.GetString() ?? string.Empty).Trim(),
                JsonValueKind.Number => prop.GetRawText().Trim(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => string.Empty
            };
        }

        private static async Task<(bool Ok, string? ErrorMessage, List<object> Items)> FetchExternalOutletItemsAsync(string cleanMobile, string cleanThanaName)
        {
            string apiUrl = $"http://182.160.103.234:8079/api_data_eprogramapi_retrives/outlet_info.json?mobileNo={Uri.EscapeDataString(cleanMobile)}&thanaName={Uri.EscapeDataString(cleanThanaName)}";
            using var response = await _externalOutletHttpClient.GetAsync(apiUrl);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return (true, null, new List<object>());
            }

            if (!response.IsSuccessStatusCode)
            {
                return (false, "Unable to fetch outlet suggestions.", new List<object>());
            }

            string jsonText = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(jsonText))
            {
                return (true, null, new List<object>());
            }

            using var doc = JsonDocument.Parse(jsonText);
            var root = doc.RootElement;
            if (!root.TryGetProperty("data", out var dataProp) || dataProp.ValueKind != JsonValueKind.Array)
            {
                return (true, null, new List<object>());
            }

            var items = new List<object>();
            foreach (var item in dataProp.EnumerateArray())
            {
                string outletCode = ReadJsonPropertyAsString(item, "outletCode");
                string outletName = ReadJsonPropertyAsString(item, "outletName");
                string outletMarketName = ReadJsonPropertyAsString(item, "outletMarketName");
                string divisionName = ReadJsonPropertyAsString(item, "divisionName");
                string districtName = ReadJsonPropertyAsString(item, "districtName");
                string itemThanaName = ReadJsonPropertyAsString(item, "thanaName");
                string outletMobileNo = ReadJsonPropertyAsString(item, "outletMobileNo");

                if (!string.IsNullOrEmpty(outletName) || !string.IsNullOrEmpty(outletMarketName))
                {
                    items.Add(new
                    {
                        outletCode,
                        outletName,
                        outletMarketName,
                        divisionName,
                        districtName,
                        thanaName = itemThanaName,
                        outletMobileNo
                    });
                }
            }

            return (true, null, items);
        }

        [HttpGet]
        public async Task<JsonResult> GetExternalOutletInfo(string? mobileNo = null, string? thanaName = null)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission.", searchMode = "", data = Array.Empty<object>() });
            }

            string cleanMobile = new string((mobileNo ?? string.Empty).Where(char.IsDigit).ToArray());
            string cleanThanaName = (thanaName ?? string.Empty).Trim();
            int divIndex = cleanThanaName.IndexOf(" (Div:", StringComparison.OrdinalIgnoreCase);
            if (divIndex >= 0)
            {
                cleanThanaName = cleanThanaName.Substring(0, divIndex).Trim();
            }

            bool hasValidMobile = cleanMobile.Length >= 10;
            bool hasPartialMobile = cleanMobile.Length > 0 && cleanMobile.Length < 10;
            bool hasThana = !string.IsNullOrEmpty(cleanThanaName);

            if (hasPartialMobile || (!hasValidMobile && !hasThana))
            {
                return Json(new { success = true, searchMode = "", data = Array.Empty<object>() });
            }

            string queryMobile = hasValidMobile ? cleanMobile : string.Empty;
            string searchMode = (hasValidMobile && hasThana)
                ? "both"
                : (hasValidMobile ? "mobile" : "thana");

            try
            {
                var result = await FetchExternalOutletItemsAsync(queryMobile, cleanThanaName);
                if (!result.Ok)
                {
                    return Json(new { success = false, message = result.ErrorMessage, searchMode, data = Array.Empty<object>() });
                }

                return Json(new { success = true, searchMode, data = result.Items });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, searchMode, data = Array.Empty<object>() });
            }
        }

        private int? ResolveThanaId(string thanaName, int? fallbackId)
        {
            var repo = new ProviderMasterRepository();
            var normalized = (thanaName ?? string.Empty).Trim();
            var item = repo.GetThanaDDL()
                .FirstOrDefault(x => string.Equals(x.ThanaName?.Trim(), normalized, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(($"{x.ThanaName} (Div:{x.DivisionName} ,Dis:{x.DistrictName})").Trim(), normalized, StringComparison.OrdinalIgnoreCase));

            return item?.ThanaId ?? fallbackId;
        }

        [HttpGet]
        public JsonResult GetThanaDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            return Json(_service.GetThanaDDL());
        }

        [HttpGet]
        public JsonResult GetProgramDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            return Json(_service.GetProgramDDL(loginUserId));
        }

        [HttpGet]
        public JsonResult GetProgramWiseUserDropdown(int? programId, int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            return Json(_service.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId));
        }

        [HttpGet]
        public JsonResult GetPermittedDropdowns()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            return Json(_service.GetPermittedDropdowns(loginUserId));
        }

        [HttpGet]
        public JsonResult GetProviderUploadLookups()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            try
            {
                var programRepo = new ProgramRepository();
                var groupDescRepo = new ProviderGroupDescriptionRepository();

                var programs = programRepo.GetAll(true);
                var descriptions = groupDescRepo.GetAll(true);

                var programCodes = programs
                    .Select(p => p.ProjectCode ?? string.Empty)
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var descriptionCodes = descriptions
                    .Select(d => d.DescriptionCode ?? string.Empty)
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                return Json(EPROGRAM.Shared.Responses.Response.Ok(new
                {
                    ProgramCodes = programCodes,
                    DescriptionCodes = descriptionCodes
                }));
            }
            catch (Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to load upload lookups.", new List<string> { ex.Message }));
            }
        }

        [HttpGet]
        public JsonResult GetProviderGroupDescriptionDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            try
            {
                var repo = new ProviderGroupDescriptionRepository();
                var list = repo.GetDropdown();
                return Json(EPROGRAM.Shared.Responses.Response.Ok(list));
            }
            catch (Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to load provider group descriptions.", new List<string> { ex.Message }));
            }
        }

        [HttpGet]
        public JsonResult GetAcademicQualificationDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            try
            {
                var repo = new AcademicQualificationRepository();
                var list = repo.GetDropdown();
                return Json(EPROGRAM.Shared.Responses.Response.Ok(list));
            }
            catch (Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to load academic qualification dropdown.", new List<string> { ex.Message }));
            }
        }

        [HttpGet]
        public JsonResult GetProfessionalQualificationDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            try
            {
                var repo = new ProfessionalQualificationRepository();
                var list = repo.GetDropdown();
                return Json(EPROGRAM.Shared.Responses.Response.Ok(list));
            }
            catch (Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to load professional qualification dropdown.", new List<string> { ex.Message }));
            }
        }

        [HttpGet]
        public JsonResult GetDoctorTypeDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            try
            {
                return Json(_service.GetDoctorTypeDDL());
            }
            catch (Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to load doctor type dropdown.", new List<string> { ex.Message }));
            }
        }

        [HttpGet]
        public IActionResult DownloadProviderUploadFormat()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(ProviderMasterList));
            }

            var headers = new[]
            {
                "ProgramCode", "ProviderCode", "ProviderName", "MobileNo", "NID", "Email", "DescriptionCode",
                "BasicTrainigDate", "DoctorType", "TFOS", "OGSB", "Gender", "DateOfBirth", "MaritalStatus", "DateOfMarriage",
                "PresentAddress", "ThanaCode", "UnionName", "Outlet", "WordOrMarket", "Remarks",
                "TradeLicense", "FocalPersonName", "FocalPersonMobileNo", "LoginName",
                "Latitude", "Longitude", "UpdateDateTime", "IsActive"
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
                "ProviderUploadFormat.xlsx"
            );
        }

        [HttpGet]
        public IActionResult DownloadProviderUpdateFormat()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have edit permission.";
                return RedirectToAction(nameof(ProviderMasterList));
            }

            var headers = new[]
            {
                "ProgramCode", "ProviderCode", "ProviderName", "MobileNo", "NID", "Email", "DescriptionCode",
                "BasicTrainigDate", "DoctorType", "TFOS", "OGSB", "Gender", "DateOfBirth", "MaritalStatus", "DateOfMarriage",
                "PresentAddress", "ThanaCode", "UnionName", "Outlet", "WordOrMarket", "Remarks",
                "TradeLicense", "FocalPersonName", "FocalPersonMobileNo", "LoginName",
                "Latitude", "Longitude", "UpdateDateTime", "IsActive"
            };

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("UpdateFormat");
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
                "ProviderUpdateFormat.xlsx"
            );
        }

        [HttpPost]
        public JsonResult UploadProviderExcel(IFormFile file, string? mode = "upload")
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            bool isUpdateMode = string.Equals(mode, "update", StringComparison.OrdinalIgnoreCase);
            if (isUpdateMode && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have edit permission." });
            }
            if (!isUpdateMode && !permission.CanAdd)
            {
                return Json(new { success = false, message = "You do not have add permission." });
            }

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
                isUpdateMode = string.Equals(mode, "update", StringComparison.OrdinalIgnoreCase);

                var uploadRequiredHeaders = new[]
                {
                    "ProgramCode", "ProviderCode", "ProviderName", "MobileNo", "NID", "Email", "DescriptionCode",
                    "BasicTrainigDate", "DoctorType", "TFOS", "OGSB", "Gender", "DateOfBirth", "MaritalStatus", "DateOfMarriage",
                    "PresentAddress", "ThanaCode", "UnionName", "WordOrMarket", "Remarks",
                    "TradeLicense", "FocalPersonName", "FocalPersonMobileNo",
                    "Latitude", "Longitude", "UpdateDateTime", "IsActive"
                };
                var updateRequiredHeaders = new[] { "ProviderCode", "ProgramCode" };
                var requiredHeaders = isUpdateMode ? updateRequiredHeaders : uploadRequiredHeaders;

                var missing = requiredHeaders
                    .Where(h => !headerMap.ContainsKey(NormalizeHeader(h)))
                    .ToList();

                if (missing.Count > 0)
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Missing header(s): " + string.Join(", ", missing)));

                var rows = new List<ProviderUploadRowDao>();
                var lastRow = ws.LastRowUsed();
                if (lastRow == null)
                    return Json(EPROGRAM.Shared.Responses.Response.Ok(new { Items = rows, TotalCount = 0 }));

                for (int r = headerRow.RowNumber() + 1; r <= lastRow.RowNumber(); r++)
                {
                    var row = ws.Row(r);
                    if (IsRowEmpty(row, headerMap, headerMap.Keys))
                        continue;

                    var item = new ProviderUploadRowDao
                    {
                        ProgramCode = GetCellString(row, headerMap, "ProgramCode"),
                        ProviderCode = GetCellString(row, headerMap, "ProviderCode"),
                        ProviderName = GetCellString(row, headerMap, "ProviderName"),
                        MobileNo = GetCellString(row, headerMap, "MobileNo"),
                        NID = GetCellString(row, headerMap, "NID"),
                        Email = GetCellString(row, headerMap, "Email"),
                        DescriptionCode = GetCellString(row, headerMap, "DescriptionCode"),
                        BasicTrainingDate = GetCellDate(row, headerMap, "BasicTrainigDate"),
                        DoctorType = GetCellString(row, headerMap, "DoctorType"),
                        IsTFOS = GetCellBool(row, headerMap, "TFOS"),
                        IsOGSB = GetCellBool(row, headerMap, "OGSB"),
                        Gender = GetCellString(row, headerMap, "Gender"),
                        DateOfBirth = GetCellDate(row, headerMap, "DateOfBirth"),
                        MaritalStatus = GetCellString(row, headerMap, "MaritalStatus"),
                        DateOfMarriage = GetCellDate(row, headerMap, "DateOfMarriage"),
                        PresentAddress = GetCellString(row, headerMap, "PresentAddress"),
                        ThanaCode = GetCellString(row, headerMap, "ThanaCode"),
                        UnionName = GetCellString(row, headerMap, "UnionName"),
                        Outlet = GetCellString(row, headerMap, "Outlet"),
                        WardOrMarket = GetCellString(row, headerMap, "WordOrMarket"),
                        Remarks = GetCellString(row, headerMap, "Remarks"),
                        TradeLicense = GetCellString(row, headerMap, "TradeLicense"),
                        FocalPersonName = GetCellString(row, headerMap, "FocalPersonName"),
                        FocalPersonMobileNo = GetCellString(row, headerMap, "FocalPersonMobileNo"),
                        LoginName = GetCellString(row, headerMap, "LoginName"),
                        Latitude = GetCellDecimal(row, headerMap, "Latitude"),
                        Longitude = GetCellDecimal(row, headerMap, "Longitude"),
                        UpdateDateTime = GetCellDate(row, headerMap, "UpdateDateTime"),
                        IsActive = GetCellBool(row, headerMap, "IsActive")
                    };

                    rows.Add(item);
                }

                var existingMobiles = new List<string>();
                var existingProviderCodes = new List<string>();

                if (!isUpdateMode)
                {
                    var duplicateMobiles = rows
                        .Select(x => (x.MobileNo ?? string.Empty).Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .GroupBy(x => x, StringComparer.OrdinalIgnoreCase)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key)
                        .ToList();

                    var duplicateProviderCodes = rows
                        .Select(x => (x.ProviderCode ?? string.Empty).Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .GroupBy(x => x, StringComparer.OrdinalIgnoreCase)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key)
                        .ToList();

                    if (duplicateMobiles.Count > 0 || duplicateProviderCodes.Count > 0)
                    {
                        var parts = new List<string>();
                        if (duplicateMobiles.Count > 0)
                            parts.Add("Duplicate MobileNo found: " + string.Join(", ", duplicateMobiles));
                        if (duplicateProviderCodes.Count > 0)
                            parts.Add("Duplicate ProviderCode found: " + string.Join(", ", duplicateProviderCodes));
                        return Json(EPROGRAM.Shared.Responses.Response.Fail(string.Join(" | ", parts)));
                    }

                    var repo = new ProviderMasterRepository();
                    var mobileList = rows
                        .Select(x => (x.MobileNo ?? string.Empty).Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .ToList();

                    var codeList = rows
                        .Select(x => (x.ProviderCode ?? string.Empty).Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .ToList();

                    var existing = repo.GetExistingMobilesAndCodes(mobileList, codeList);
                    existingMobiles = existing.Mobiles.ToList();
                    existingProviderCodes = existing.ProviderCodes.ToList();
                }

                return Json(EPROGRAM.Shared.Responses.Response.Ok(new
                {
                    Items = rows,
                    TotalCount = rows.Count,
                    ExistingMobiles = existingMobiles,
                    ExistingProviderCodes = existingProviderCodes
                }));
            }
            catch (Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to read Excel file.", new List<string> { ex.Message }));
            }
        }

        [HttpPost]
        public JsonResult SaveProviderExcel([FromBody] List<ProviderUploadRowDao> rows)
        {
            if (rows == null || rows.Count == 0)
                return Json(EPROGRAM.Shared.Responses.Response.Fail("No provider rows to save."));

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            if (!permission.CanAdd)
                return Json(new { success = false, message = "You do not have add permission." });

            BaseResponse resp = _service.SaveExcelUpload(rows, userId.Value);
            return Json(resp);
        }

        [HttpPost]
        public JsonResult UpdateProviderExcel([FromBody] List<ProviderUploadRowDao> rows)
        {
            if (rows == null || rows.Count == 0)
                return Json(EPROGRAM.Shared.Responses.Response.Fail("No provider rows to update."));

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            var permission = GetMenuPermission(userId);
            if (!permission.CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });

            BaseResponse resp = _service.UpdateExcelUpload(rows, userId.Value);
            return Json(resp);
        }

        private static Dictionary<string, int> BuildHeaderMap(IXLRow headerRow)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var cell in headerRow.CellsUsed())
            {
                var key = NormalizeHeader(cell.GetString());
                if (!string.IsNullOrWhiteSpace(key) && !map.ContainsKey(key))
                    map[key] = cell.Address.ColumnNumber;
            }
            return map;
        }

        private static string NormalizeHeader(string header)
        {
            return (header ?? string.Empty).Trim().Replace(" ", "").ToLowerInvariant();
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
            if (!map.TryGetValue(key, out var col)) return "";
            return row.Cell(col).GetString().Trim();
        }

        private static DateTime? GetCellDate(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out var col)) return null;

            var cell = row.Cell(col);
            if (cell.IsEmpty())
                return null;

            if (cell.DataType == XLDataType.DateTime)
                return cell.GetDateTime();

            if (cell.TryGetValue<DateTime>(out var dt))
                return dt;

            var text = cell.GetString();
            if (DateTime.TryParse(text, out var parsed))
                return parsed;

            return null;
        }

        private static bool? GetCellBool(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out var col)) return null;

            var cell = row.Cell(col);
            if (cell.IsEmpty())
                return null;

            if (cell.DataType == XLDataType.Boolean)
                return cell.GetBoolean();

            if (cell.TryGetValue<bool>(out var b))
                return b;

            var text = cell.GetString().Trim();
            if (string.IsNullOrWhiteSpace(text))
                return null;

            switch (text.ToLowerInvariant())
            {
                case "yes":
                case "y":
                case "true":
                case "1":
                    return true;
                case "no":
                case "n":
                case "false":
                case "0":
                    return false;
                default:
                    return null;
            }
        }

        private static decimal? GetCellDecimal(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out var col)) return null;

            var cell = row.Cell(col);
            if (cell.IsEmpty())
                return null;

            if (cell.TryGetValue<decimal>(out var dec))
                return dec;

            if (cell.TryGetValue<double>(out var dbl))
                return Convert.ToDecimal(dbl);

            var text = cell.GetString();
            if (decimal.TryParse(text, out var parsed))
                return parsed;

            return null;
        }

        private static int? GetCellInt(IXLRow row, Dictionary<string, int> map, string header)
        {
            var key = NormalizeHeader(header);
            if (!map.TryGetValue(key, out var col)) return null;

            var cell = row.Cell(col);
            if (cell.IsEmpty())
                return null;

            if (cell.TryGetValue<int>(out var intVal))
                return intVal;

            if (cell.TryGetValue<double>(out var dbl))
                return Convert.ToInt32(dbl);

            var text = cell.GetString().Trim();
            if (int.TryParse(text, out var parsed))
                return parsed;

            return null;
        }

    }
}





