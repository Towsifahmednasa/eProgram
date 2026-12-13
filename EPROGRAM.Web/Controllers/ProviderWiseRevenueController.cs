using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.BLL.Services.Provider;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ProviderWiseRevenueController : Controller
    {
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ProviderWiseRevenue";
        private const string MenuActionName = "ProviderWiseRevenueList";
        private readonly IProviderWiseRevenueService _service;

        public ProviderWiseRevenueController()
        {
            _service = new ProviderWiseRevenueService(new ProviderWiseRevenueRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(ProviderWiseRevenueList));
        }

        [HttpGet]
        public IActionResult ProviderWiseRevenueList()
        {
            ViewBag.CanView = CanView(HttpContext.Session.GetInt32("UserId"));
            return View();
        }

        [HttpGet]
        public JsonResult GetList(
            int? userId,
            int? programId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            if (!CanView(HttpContext.Session.GetInt32("UserId")))
                return Json(new { success = false, message = "You do not have view permission." });

            BaseResponse response = _service.GetList(
                userId,
                programId,
                divisionalOfficeId,
                regionalOfficeId,
                areaOfficeId,
                fromDate,
                toDate);

            return Json(response);
        }

        [HttpGet]
        public JsonResult GetPrograms()
        {
            try
            {
                var data = new ProgramRepository()
                    .GetAll(true)
                    .Select(x => new { programId = x.ProjectId, programName = x.ProjectName })
                    .ToList();
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetProgramWiseUsers(int? programId, int? areaOfficeId)
        {
            if (!CanView(HttpContext.Session.GetInt32("UserId")))
                return Json(new { success = false, message = "You do not have view permission." });

            try
            {
                var data = new ProviderWiseRevenueRepository()
                    .GetProgramWiseUserDropdown(programId, areaOfficeId);
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load users.",
                    errors = new[] { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetDivisionalOffices()
        {
            try
            {
                return Json(new
                {
                    success = true,
                    data = new DivisionalOfficeRepository().GetDropdown(true)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetRegionalOffices(int divisionalOfficeId)
        {
            try
            {
                return Json(new
                {
                    success = true,
                    data = new RegionalOfficeRepository()
                        .GetByDivisional(divisionalOfficeId)
                        .Where(x => x.IsActive)
                        .ToList()
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetAreaOffices(int regionalOfficeId)
        {
            try
            {
                return Json(new
                {
                    success = true,
                    data = new AreaOfficeRepository()
                        .GetByRegional(regionalOfficeId)
                        .Where(x => x.IsActive)
                        .ToList()
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private static bool CanView(int? loginUserId)
        {
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return false;

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                DataTable? table = db.GetDataTable(
                    PermissionSpName,
                    new List<SqlParameter>
                    {
                        new SqlParameter("@LoginUserId", loginUserId.Value),
                        new SqlParameter("@ControllerName", MenuControllerName),
                        new SqlParameter("@ActionName", MenuActionName)
                    });

                return table != null
                    && table.Rows.Count > 0
                    && table.Columns.Contains("CanView")
                    && table.Rows[0]["CanView"] != DBNull.Value
                    && Convert.ToBoolean(table.Rows[0]["CanView"]);
            }
            catch
            {
                return false;
            }
            finally
            {
                db.SqlConnectionClose();
            }
        }
    }
}
