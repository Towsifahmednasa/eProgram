using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace EPROGRAM.Web.Filters
{
    // ASP.NET Core filter – NOT System.Web.Mvc
    public class SessionAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // ASP.NET Core HttpContext
            var httpContext = context.HttpContext;

            // We set this in AccountController.DoLogin
            var userId = httpContext.Session.GetInt32("UserId");

            if (!userId.HasValue)
            {
                bool isAjax = httpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest"
                    || httpContext.Request.Headers["Accept"].ToString().Contains("application/json")
                    || (httpContext.Request.Path.Value?.Contains("/Get") == true);

                if (isAjax)
                {
                    context.Result = new JsonResult(new
                    {
                        success = false,
                        message = "Session expired. Please login again.",
                        isSessionExpired = true
                    });
                    return;
                }

                // No session -> redirect to Login
                context.Result = new RedirectToActionResult(
                    actionName: "Login",
                    controllerName: "Account",
                    routeValues: null
                );
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
