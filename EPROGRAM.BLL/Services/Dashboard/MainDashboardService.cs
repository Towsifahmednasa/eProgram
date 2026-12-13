using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Dashboard;
using EPROGRAM.DAL.Repositories.Dashboard;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Dashboard
{
    public class MainDashboardService : IMainDashboardService
    {
        private readonly MainDashboardRepository _repository;

        public MainDashboardService(MainDashboardRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetProgramTabs(int loginUserId)
        {
            try
            {
                var tabs = _repository.GetProgramTabsForUser(loginUserId);
                return Response.Ok(tabs);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load dashboard program tabs.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetDashboardData(int loginUserId, int? programId, DateTime? fromDate, DateTime? toDate, int? bspRegionalOfficeId = null, int? bspAreaOfficeId = null, int? bspDistrictId = null, int? bspThanaId = null)
        {
            try
            {
                var data = _repository.GetDashboardData(loginUserId, programId, fromDate, toDate, bspRegionalOfficeId, bspAreaOfficeId, bspDistrictId, bspThanaId);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load main dashboard data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetBlueStarBspCoverageRows(int? programId, DateTime? fromDate, DateTime? toDate, int? regionalOfficeId, int? areaOfficeId, int? districtId, int? thanaId)
        {
            try
            {
                var rows = _repository.GetBlueStarBspCoverageRowsForFilter(programId, fromDate, toDate, regionalOfficeId, areaOfficeId, districtId, thanaId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load BSP coverage data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetRoseStarActiveDistrictRows(int? programId, int? divisionId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var rows = _repository.GetRoseStarActiveDistrictRowsForFilter(programId, divisionId, fromDate, toDate);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Rose Star active district data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetRoseStarPoFoVisitRows(int? programId, DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            try
            {
                var rows = _repository.GetRoseStarPoFoVisitRowsForFilter(programId, fromDate, toDate, areaOfficeId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Rose Star PO visit data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetGreenStarSalesVolumeRows(DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            try
            {
                var rows = _repository.GetGreenStarSalesVolumeRowsForFilter(fromDate, toDate, areaOfficeId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Green Star sales volume data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetSalesRevenueRows(string starType, DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            try
            {
                var rows = _repository.GetSalesRevenueRowsForFilter(starType, fromDate, toDate, areaOfficeId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load sales revenue data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetPinkStarTrainingStatusRows(DateTime? fromDate, DateTime? toDate, int? areaOfficeId)
        {
            try
            {
                return Response.Ok(_repository.GetPinkStarTrainingStatusRowsForFilter(fromDate, toDate, areaOfficeId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Pink Star training status.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetBlueStarSalesRows(
            DateTime? fromDate,
            DateTime? toDate,
            int? areaOfficeId,
            string? programOfficerId,
            string? productCode)
        {
            try
            {
                var rows = _repository.GetBlueStarSalesRowsForFilter(
                    fromDate,
                    toDate,
                    areaOfficeId,
                    programOfficerId,
                    productCode);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Blue Star sales data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetGreenStarSignboardStatusDetails(string? status, DateTime? fromDate, DateTime? toDate, int? areaOfficeId, int? districtId, int? thanaId)
        {
            try
            {
                var rows = _repository.GetGreenStarSignboardStatusDetails(status, fromDate, toDate, areaOfficeId, districtId, thanaId);
                return Response.Ok(rows);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Green Star signboard status details.", new List<string> { ex.Message });
            }
        }
    }
}
