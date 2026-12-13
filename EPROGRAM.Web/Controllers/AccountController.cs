using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

using EPROGRAM.BLL.Interfaces.Auth;
using EPROGRAM.BLL.Services.Auth;      // ? needed for AuthService
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.Shared.Responses;
using EPROGRAM.Web.Extensions;
using EPROGRAM.Web.Services;

namespace EPROGRAM.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        // Simple manual wiring (no DI container yet)
        public AccountController()
        {
            _authService = new AuthService(new AuthUserRepository());
        }

        // ----------------- LOGIN PAGE (GET) -----------------
        [HttpGet]
        public IActionResult Login()
        {
            // If already logged in, redirect to Home
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId.HasValue && userId.Value > 0)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(); // Views/Account/Login.cshtml
        }

        // ----------------- LOGIN (AJAX POST) -----------------
        [HttpPost]
        public IActionResult DoLogin(string loginName, string password)
        {
            try
            {
                BaseResponse resp = _authService.Login(loginName, password);

                if (!resp.Success)
                {
                    return Json(new
                    {
                        success = false,
                        message = resp.Message,
                        errors = resp.Errors
                    });
                }

                var successResp = resp as SuccessResponse<AuthUserDao>;
                var user = successResp?.Data;

                if (user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "User not found in response."
                    });
                }

                // ===================== SESSION SETUP =====================

                // Core identity
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("UserName", user.UserName ?? string.Empty);
                HttpContext.Session.SetString("FullName", user.UserName ?? string.Empty); // for any old code
                HttpContext.Session.SetString("LoginName", user.LoginName ?? string.Empty);

                // HR mapping
                HttpContext.Session.SetString("HrUserId", user.HrUserId ?? string.Empty);

                // Location / hierarchy mapping (nullable ints)
                if (user.DivisionId.HasValue)
                    HttpContext.Session.SetInt32("DivisionId", user.DivisionId.Value);

                if (user.RegionId.HasValue)
                    HttpContext.Session.SetInt32("RegionId", user.RegionId.Value);

                if (user.AreaOfficeId.HasValue)
                    HttpContext.Session.SetInt32("AreaOfficeId", user.AreaOfficeId.Value);

                if (user.SupervisorId.HasValue)
                    HttpContext.Session.SetInt32("SupervisorId", user.SupervisorId.Value);

                if (user.DesignationId.HasValue)
                    HttpContext.Session.SetInt32("DesignationId", user.DesignationId.Value);

                if (user.UserRoleId.HasValue)
                    HttpContext.Session.SetInt32("UserRoleId", user.UserRoleId.Value);

                HttpContext.Session.SetString("UserRole", user.RoleName ?? string.Empty);

                // Access flags
                HttpContext.Session.SetString("IsWebUser", user.IsWebUser ? "1" : "0");
                HttpContext.Session.SetString("IsAppsUser", user.IsAppsUser ? "1" : "0");
                HttpContext.Session.SetString("IsGlobalAccess", user.IsGlobalAccess ? "1" : "0");
                HttpContext.Session.SetString("IsMainDashboard", user.IsMainDashboard ? "1" : "0");
                HttpContext.Session.SetString("IsDepotDashboard", user.IsDepotDashboard ? "1" : "0");
                HttpContext.Session.SetString("IsExpProduct", user.IsExpProduct ? "1" : "0");

                // Default project (if you still use it)
                if (user.DefaultProjectId.HasValue)
                {
                    HttpContext.Session.SetInt32("DefaultProjectId", user.DefaultProjectId.Value);
                    HttpContext.Session.SetString("DefaultProjectName", user.DefaultProjectName ?? string.Empty);
                }

                var menuService = new MenuService();
                var menuList = menuService.GetMenuStepOne(user.UserId);
                HttpContext.Session.SetObject("MenuList", menuList);

                return Json(new
                {
                    success = true,
                    message = resp.Message,
                    redirectUrl = Url.Action("Index", "Home")
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Login error occurred.",
                    errors = new[] { ex.Message }
                });
            }
        }

        // ----------------- LOGOUT -----------------
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
        // ----------------- CHANGE PASSWORD (AJAX POST) -----------------
        [HttpPost]
        public IActionResult ChangePassword([FromBody] ChangePasswordRequestDao model)
        {
            try
            {
                int? userId = HttpContext.Session.GetInt32("UserId");
                if (!userId.HasValue || userId.Value <= 0)
                {
                    return Json(new { success = false, message = "Session expired. Please login again." });
                }

                if (model == null)
                {
                    return Json(new { success = false, message = "Invalid request data." });
                }

                BaseResponse resp = _authService.ChangePassword(
                    userId.Value,
                    model.CurrentPassword,
                    model.NewPassword,
                    model.ConfirmPassword);

                return Json(new
                {
                    success = resp.Success,
                    message = resp.Message,
                    errors = resp.Errors
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while changing password.",
                    errors = new[] { ex.Message }
                });
            }
        }
    }

}
