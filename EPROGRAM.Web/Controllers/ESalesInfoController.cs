using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.BLL.Interfaces.ESalesInfo;
using EPROGRAM.BLL.Services.ESalesInfo;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.ESalesInfo;
using EPROGRAM.DAO.Entities.ESalesInfo;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ESalesInfoController : Controller
    {
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ESalesInfo";
        private const string MenuActionName = "ESalesInfoList";
        private readonly IESalesInfo _service;

        public ESalesInfoController()
        {
            _service = new ESalesInfoService(new ESalesInfoRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(ESalesInfoList));
        }

        [HttpGet]
        public IActionResult ESalesInfoList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            ViewBag.CanView = GetMenuPermission(loginUserId).CanView;
            return View();
        }

        [HttpGet]
        public JsonResult GetList(
            DateTime? fromDate,
            DateTime? toDate,
            string? searchText,
            int pageNumber = 1,
            int pageSize = 10)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            if (!GetMenuPermission(loginUserId).CanView)
                return Json(new { success = false, message = "You do not have view permission." });

            var filter = new ESalesInfoListFilterDao
            {
                FromDate = fromDate,
                ToDate = toDate,
                SearchText = searchText ?? string.Empty,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return Json(_service.GetList(filter));
        }

        private sealed class MenuPermission
        {
            public bool CanView { get; set; }
        }

        private static MenuPermission GetMenuPermission(int? loginUserId)
        {
            var permission = new MenuPermission();
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return permission;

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

                if (table != null && table.Rows.Count > 0 && table.Columns.Contains("CanView"))
                    permission.CanView = table.Rows[0]["CanView"] != DBNull.Value && Convert.ToBoolean(table.Rows[0]["CanView"]);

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
    }
}
