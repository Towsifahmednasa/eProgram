using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.BLL.Interfaces.ESalesProductInfo;
using EPROGRAM.BLL.Services.ESalesProductInfo;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.ESalesProductInfo;
using EPROGRAM.DAO.Entities.ESalesProductInfo;
using EPROGRAM.Web.Filters;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ESalesProductInfoController : Controller
    {
        private const string PermissionSpName = "sp_MenuPermission_GetByUserAndRoute";
        private const string MenuControllerName = "ESalesProductInfo";
        private const string MenuActionName = "ESalesProductInfoList";
        private readonly IESalesProductInfo _service;

        public ESalesProductInfoController()
        {
            _service = new ESalesProductInfoService(new ESalesProductInfoRepository());
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(ESalesProductInfoList));
        }

        [HttpGet]
        public IActionResult ESalesProductInfoList()
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            var permission = GetMenuPermission(loginUserId);
            ViewBag.CanView = permission.CanView;
            ViewBag.CanEdit = permission.CanEdit;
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

            var filter = new ESalesProductInfoListFilterDao
            {
                FromDate = fromDate,
                ToDate = toDate,
                SearchText = searchText ?? string.Empty,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return Json(_service.GetList(filter));
        }

        [HttpGet]
        public JsonResult GetById(int id)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            if (!GetMenuPermission(loginUserId).CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });

            return Json(_service.GetById(id));
        }

        [HttpPost]
        public JsonResult Update([FromBody] ESalesProductInfoUpdateDao model)
        {
            int? loginUserId = HttpContext.Session.GetInt32("UserId");
            if (!loginUserId.HasValue || loginUserId.Value <= 0)
                return Json(new { success = false, message = "Session expired. Please login again." });

            if (!GetMenuPermission(loginUserId).CanEdit)
                return Json(new { success = false, message = "You do not have edit permission." });

            return Json(_service.Update(model));
        }

        private sealed class MenuPermission
        {
            public bool CanView { get; set; }
            public bool CanEdit { get; set; }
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

                if (table != null && table.Rows.Count > 0 && table.Columns.Contains("CanEdit"))
                    permission.CanEdit = table.Rows[0]["CanEdit"] != DBNull.Value && Convert.ToBoolean(table.Rows[0]["CanEdit"]);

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
