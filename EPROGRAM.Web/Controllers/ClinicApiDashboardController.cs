using EPROGRAM.Web.Filters;
using EPROGRAM.Web.Services.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class ClinicApiDashboardController : Controller
    {
        private readonly ClinicApiDashboardService _service = new();

        [HttpGet]
        public async Task<IActionResult> GetClinicSummary(DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken)
        {
            if (!fromDate.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "From Date is required."
                });
            }

            if (!toDate.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "To Date is required."
                });
            }

            try
            {
                var data = await _service.GetClinicSummaryAsync(fromDate.Value, toDate.Value, cancellationToken);
                return Json(new
                {
                    success = true,
                    data
                });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return new EmptyResult();
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to load clinic data from the external API."
                });
            }
        }
    }
}
