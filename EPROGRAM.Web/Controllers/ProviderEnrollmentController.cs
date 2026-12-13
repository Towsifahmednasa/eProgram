using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.BLL.Services.Provider;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;


namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ProviderEnrollmentController : Controller
    {
        private readonly IProviderEnrollmentService _service;
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ProviderEnrollment";
        private const string MenuActionName = "ProviderEnrollmentList";

        private sealed class MenuPermission
        {
            public bool CanAdd { get; set; }
            public bool CanEdit { get; set; }
            public bool CanView { get; set; }
        }

        public ProviderEnrollmentController()
        {
            _service = new ProviderEnrollmentService(new ProviderEnrollmentRepository());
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

        [HttpGet]
        public IActionResult Index()
        {
            return View("ProviderEnrollmentList");
        }

        [HttpGet]
        public IActionResult ProviderEnrollmentList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId)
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
                userId,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                loginUserId);
            return Json(resp);
        }

        [HttpGet]
        public JsonResult GetProgramWiseUsers(int? programId, int? areaOfficeId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            BaseResponse resp = _service.GetProgramWiseUsers(programId, areaOfficeId, loginUserId);
            return Json(resp);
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

            BaseResponse resp = _service.GetPermittedDropdowns(loginUserId);
            return Json(resp);
        }

        [HttpGet]
        public IActionResult ProviderEnrollmentEntry(int? id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEditMode = (id ?? 0) > 0;
            if (!isEditMode && !permission.CanAdd)
            {
                TempData["ErrorMessage"] = "You do not have add permission.";
                return RedirectToAction(nameof(ProviderEnrollmentList));
            }

            if (isEditMode && !permission.CanView && !permission.CanEdit)
            {
                TempData["ErrorMessage"] = "You do not have view/edit permission.";
                return RedirectToAction(nameof(ProviderEnrollmentList));
            }

            ViewBag.ProviderId = id;
            ViewBag.CanAdd = permission.CanAdd;
            ViewBag.CanEdit = permission.CanEdit;
            ViewBag.CanView = permission.CanView;

            ProviderMasterListDao? provider = null;
            if (isEditMode)
            {
                var resp = _service.GetById(id!.Value) as SuccessResponse<ProviderMasterListDao>;
                provider = resp?.Data;
                if (provider == null)
                {
                    TempData["ErrorMessage"] = "Provider not found.";
                    return RedirectToAction(nameof(ProviderEnrollmentList));
                }
            }

            return View(provider);
        }

        [HttpPost]
        public JsonResult SaveProviderEnrollment([FromBody] ProviderMasterUpdateDao model)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);

            bool isEdit = model.ProviderId > 0;
            if (!isEdit && !permission.CanAdd)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("You do not have add permission."));
            }
            if (isEdit && !permission.CanEdit)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("You do not have edit permission."));
            }

            if (!loginUserId.HasValue || loginUserId.Value <= 0)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Session expired. Please login again."));
            }

            if (model == null)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Invalid enrollment data."));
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

                if (string.IsNullOrWhiteSpace(model.ProviderName))
                {
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Provider Name is required."));
                }

                if (string.IsNullOrWhiteSpace(model.MobileNo))
                {
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Mobile No is required."));
                }

                if (!model.ProgramId.HasValue || model.ProgramId.Value <= 0)
                {
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Program Name is required."));
                }

                if (!model.BasicTrainingDate.HasValue || model.BasicTrainingDate.Value == DateTime.MinValue)
                {
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Basic Training Date is required."));
                }

                if (string.IsNullOrWhiteSpace(model.Outlet))
                {
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Location/Area name is required."));
                }

                if (!model.ThanaId.HasValue || model.ThanaId.Value <= 0)
                {
                    return Json(EPROGRAM.Shared.Responses.Response.Fail("Thana/Upazila is required."));
                }



                // Check group type from DB
                string groupType = "";
                if (model.ProviderGroupDescriptionId.HasValue && model.ProviderGroupDescriptionId.Value > 0)
                {
                    var groupRepo = new EPROGRAM.DAL.Repositories.ProgramManagement.ProviderGroupDescriptionRepository();
                    var groupObj = groupRepo.GetById(model.ProviderGroupDescriptionId.Value);
                    if (groupObj != null)
                    {
                        groupType = (groupObj.GroupType ?? "").Trim().ToLower();
                        if (string.IsNullOrWhiteSpace(groupType))
                        {
                            groupType = (groupObj.ProviderGroupDescriptionName ?? "").Trim().ToLower();
                        }
                    }
                }

                if (groupType == "institute" || groupType == "ngo")
                {
                    if (string.IsNullOrWhiteSpace(model.InstituteFocalPersonName))
                    {
                        return Json(EPROGRAM.Shared.Responses.Response.Fail("Institute Focal Person Name is required."));
                    }

                    if (string.IsNullOrWhiteSpace(model.InstituteFocalPersonMobileNo))
                    {
                        return Json(EPROGRAM.Shared.Responses.Response.Fail("Institute Focal Person Mobile No is required."));
                    }

                    if (!System.Text.RegularExpressions.Regex.IsMatch(model.InstituteFocalPersonMobileNo, @"^\d{11}$"))
                    {
                        return Json(EPROGRAM.Shared.Responses.Response.Fail("Institute Focal Person Mobile No must be exactly 11 digits."));
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(model.Gender))
                    {
                        return Json(EPROGRAM.Shared.Responses.Response.Fail("Gender is required."));
                    }

                    if (groupType == "doctor" || groupType == "mbbs")
                    {
                        if (!model.DoctorTypeId.HasValue || model.DoctorTypeId.Value <= 0)
                        {
                            return Json(EPROGRAM.Shared.Responses.Response.Fail("Doctor Type is required."));
                        }

                        if (model.IsTFOS != true)
                        {
                            model.IsTrainingRequired = null;
                        }

                        if (!string.IsNullOrWhiteSpace(model.FocalPersonMobileNo)
                            && !System.Text.RegularExpressions.Regex.IsMatch(model.FocalPersonMobileNo, @"^\d{11}$"))
                        {
                            return Json(EPROGRAM.Shared.Responses.Response.Fail("Focal Person Mobile No must be exactly 11 digits."));
                        }
                    }
                }



                BaseResponse resp = _service.SaveProviderEnrollment(model, loginUserId.Value);
                return Json(resp);
            }
            catch (Exception ex)
            {
                return Json(EPROGRAM.Shared.Responses.Response.Fail("Failed to save provider enrollment.", new List<string> { ex.Message }));
            }
        }

        [HttpGet]
        public JsonResult GetGroupTypesByProgram(int programId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            BaseResponse resp = _service.GetGroupTypesByProgram(programId);
            return Json(resp);
        }

        [HttpGet]
        public JsonResult GetDocumentTypesByProgram(int programId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var query = @"
SELECT DT.DocumentTypeId, DT.DocumentTypeName, DT.DocumentTypeCode
FROM dbo.tbl_PM_ProgramDocumentType PDT WITH (NOLOCK)
INNER JOIN dbo.tbl_Program_DocumentType DT WITH (NOLOCK)
    ON PDT.DocumentTypeId = DT.DocumentTypeId
WHERE PDT.ProgramId = @ProgramId AND PDT.IsActive = 1 AND DT.IsActive = 1
ORDER BY DT.DocumentTypeName;";

                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", programId)
                };

                DataTable? dt = db.GetDataTableByQuery(query, param);
                db.SqlConnectionClose();

                var list = new List<object>();
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        list.Add(new
                        {
                            DocumentTypeId = Convert.ToInt32(row["DocumentTypeId"]),
                            DocumentTypeName = Convert.ToString(row["DocumentTypeName"]),
                            DocumentTypeCode = Convert.ToString(row["DocumentTypeCode"])
                        });
                    }
                }

                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                db.SqlConnectionClose(true);
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetGeoDivisions()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            try
            {
                var repo = new EPROGRAM.DAL.Repositories.Geo.GeoDivisionRepository();
                var list = repo.GetAll();
                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetGeoDistricts(int divisionId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            try
            {
                if (divisionId <= 0) return Json(new { success = true, data = new List<EPROGRAM.DAO.Entities.Geo.GeoDistrictDao>() });
                var repo = new EPROGRAM.DAL.Repositories.Geo.GeoDistrictRepository();
                var list = repo.GetByDivision(divisionId);
                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetGeoThanas(int districtId)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            if (!permission.CanView && !permission.CanAdd && !permission.CanEdit)
            {
                return Json(new { success = false, message = "You do not have permission." });
            }

            try
            {
                if (districtId <= 0) return Json(new { success = true, data = new List<EPROGRAM.DAO.Entities.Geo.GeoThanaDao>() });
                var repo = new EPROGRAM.DAL.Repositories.Geo.GeoThanaRepository();
                var list = repo.GetByDistrict(districtId);
                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetProgramDDL()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue) return Json(new { success = false, message = "Session expired." });

            BaseResponse resp = _service.GetProgramDDL(loginUserId.Value);
            return Json(resp);
        }

        [HttpGet]
        public JsonResult GetAcademicQualificationDDL()
        {
            BaseResponse resp = _service.GetAcademicQualificationDDL();
            return Json(resp);
        }

        [HttpGet]
        public JsonResult GetProfessionalQualificationDDL()
        {
            BaseResponse resp = _service.GetProfessionalQualificationDDL();
            return Json(resp);
        }

        [HttpGet]
        public JsonResult GetOfficeAreaDDL()
        {
            BaseResponse resp = _service.GetOfficeAreaDDL();
            return Json(resp);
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
                var repo = new ProviderMasterRepository();
                var list = repo.GetDoctorTypeDDL();
                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}

