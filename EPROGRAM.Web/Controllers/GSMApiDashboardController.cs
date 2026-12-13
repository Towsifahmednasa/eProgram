using EPROGRAM.Web.Filters;
using EPROGRAM.Web.Services.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace EPROGRAM.Web.Controllers
{
    [SessionAuthorize]
    public class GSMApiDashboardController : Controller
    {
        private readonly GSMApiService _service = new();

        [HttpGet]
        public async Task<IActionResult> GetNgoSalesSummary(
            DateTime? fromDate,
            DateTime? toDate,
            CancellationToken cancellationToken)
        {
            if (!fromDate.HasValue || !toDate.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "From Date and To Date are required."
                });
            }

            try
            {
                var data = await _service.GetNgoSalesSummaryAsync(
                    fromDate.Value,
                    toDate.Value,
                    cancellationToken);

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
                    message = "Failed to load NGO sales data from the GSM API."
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetProductVolume(
            DateTime? fromDate,
            DateTime? toDate,
            CancellationToken cancellationToken)
        {
            if (!fromDate.HasValue || !toDate.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "From Date and To Date are required."
                });
            }

            try
            {
                var data = await _service.GetProductVolumeAsync(
                    fromDate.Value,
                    toDate.Value,
                    cancellationToken);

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
                    message = "Failed to load product volume data from the GSM API."
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetStaffSummary(CancellationToken cancellationToken)
        {
            try
            {
                var data = await _service.GetStaffSummaryAsync(cancellationToken);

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
                    message = "Failed to load staff summary data from the GSM API."
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetExecutiveSummary(
            DateTime? fromDate,
            DateTime? toDate,
            CancellationToken cancellationToken)
        {
            if (!fromDate.HasValue || !toDate.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "From Date and To Date are required."
                });
            }

            try
            {
                var data = await _service.GetExecutiveSummaryAsync(
                    fromDate.Value,
                    toDate.Value,
                    cancellationToken);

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
                    message = "Failed to load executive summary data from the GSM API."
                });
            }
        }
    }
}
