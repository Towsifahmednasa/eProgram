using EPROGRAM.BLL.Interfaces;
using EPROGRAM.BLL.Interfaces.ErrorLog;
using EPROGRAM.DAO.Entities;
using EPROGRAM.DAO.Entities.ErrorLog;
using EPROGRAM.Shared;
using System.Net;

namespace EPROGRAM.Web.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(
            RequestDelegate next,
            ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception for {Path}", context.Request.Path);

                try
                {
                    var errorLogService = context.RequestServices
                        .GetRequiredService<IErrorLogService>();

                    var ip =
                        context.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                        ?? context.Connection.RemoteIpAddress?.ToString();

                    var log = new ErrorLogDao
                    {
                        Application = AppConstants.ApplicationName,
                        Level = "Error",
                        Message = ex.Message,
                        Exception = ex.ToString(),
                        Url = context.Request.Path + context.Request.QueryString,
                        HttpMethod = context.Request.Method,
                        UserName = context.User?.Identity?.Name ?? "Anonymous",
                        IpAddress = ip,
                        UserAgent = context.Request.Headers["User-Agent"].ToString()
                    };

                    errorLogService.LogException(log);
                }
                catch
                {
                    // never throw from error handler
                }

                if (context.Response.HasStarted)
                    throw;

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var isJsonRequest =
                    context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                    context.Request.Headers["Accept"].ToString().Contains("application/json");

                if (isJsonRequest)
                {
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(
                        @"{ ""success"": false, ""message"": ""Internal server error"" }");
                }
                else
                {
                    await context.Response.WriteAsync(
                        "Something went wrong. Please try again later.");
                }
            }
        }

    }
}
