using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.DAL.Repositories.Menu;
using EPROGRAM.DAO.Entities.Menu;
using EPROGRAM.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class MenuGroupController : Controller
    {
        private readonly MenuGroupRepository _repo = new MenuGroupRepository();

        // -------- Views --------

        [HttpGet]
        public IActionResult MenuGroupList()
        {
            return View();
        }

        [HttpGet]
        public IActionResult MenuGroupEntry(int? id)
        {
            ViewBag.MenuGroupMasterId = id;
            return View();
        }

        // -------- APIs --------

        [HttpGet]
        public JsonResult GetAll()
        {
            try
            {
                var data = _repo.GetAll();
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load menu groups.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetMenuItems(int moduleId = 14)
        {
            try
            {
                var data = _repo.GetMenuItems(moduleId);
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load menu items.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetById(int id)
        {
            try
            {
                var master = _repo.GetById(id);
                if (master == null)
                {
                    return Json(new { success = false, message = "Menu group not found." });
                }

                master.Details = _repo.GetDetailsByMaster(id);
                return Json(new { success = true, data = master });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load menu group.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet]
        public JsonResult GetByRoleId(int roleId)
        {
            try
            {
                if (roleId <= 0)
                    return Json(new { success = true, data = (MenuGroupMasterDao?)null });

                var master = _repo.GetByRoleId(roleId);
                if (master == null)
                    return Json(new { success = true, data = (MenuGroupMasterDao?)null });

                master.Details = _repo.GetDetailsByMaster(master.MenuGroupMasterId);
                return Json(new { success = true, data = master });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load menu group by role.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] MenuGroupMasterDao model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            var errors = new List<string>();
            if (model == null)
            {
                errors.Add("Invalid payload.");
            }
            else
            {
                if (!model.UserRoleId.HasValue || model.UserRoleId.Value <= 0)
                    errors.Add("User Role is required.");

                var details = (model.Details ?? new List<MenuGroupDetailDao>())
                    .Where(d => d.CanAdd || d.CanEdit || d.CanView)
                    .ToList();

                if (!details.Any())
                    errors.Add("Please select at least one menu with permission.");

                model.Details = details;
            }

            if (errors.Count > 0)
            {
                return Json(new { success = false, message = "Validation error.", errors });
            }

            try
            {
                bool isNew = model.MenuGroupMasterId == 0;
                int id = _repo.SaveWithDetails(model, userId.Value);

                return Json(new
                {
                    success = true,
                    message = isNew ? "Menu group created successfully." : "Menu group updated successfully.",
                    id
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to save menu group.",
                    errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            try
            {
                bool ok = _repo.Delete(id);
                return Json(new { success = ok, message = ok ? "Menu group deleted." : "Delete failed." });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to delete menu group.",
                    errors = new List<string> { ex.Message }
                });
            }
        }
    }
}
