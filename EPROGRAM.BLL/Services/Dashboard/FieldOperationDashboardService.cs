using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.Dashboard;
using EPROGRAM.DAL.Repositories.Dashboard;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Dashboard
{
    public class FieldOperationDashboardService : IFieldOperationDashboardService
    {
        private readonly FieldOperationDashboardRepository _repository;

        public FieldOperationDashboardService(FieldOperationDashboardRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetDashboardData(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var data = _repository.GetDashboardData(programId, fromDate, toDate);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load field operation dashboard data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramDropdown()
        {
            try
            {
                var data = _repository.GetProgramDropdown();
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program dropdown data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetPoFoDropdown()
        {
            try
            {
                var data = _repository.GetPoFoDropdown();
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load PO/FO dropdown data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProductTargetAchievement(
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            string? officerId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            try
            {
                var data = _repository.GetProductTargetAchievement(divisionalOfficeId, regionalOfficeId, areaOfficeId, officerId, fromDate, toDate);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load product target vs achievement data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetRevenueTargetAchievement(
            int? financialYearId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            try
            {
                var data = _repository.GetRevenueTargetAchievement(financialYearId, fromDate, toDate);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load revenue target vs achievement data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProductWiseOutletCoverage(
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            try
            {
                var data = _repository.GetProductWiseOutletCoverage(divisionalOfficeId, regionalOfficeId, areaOfficeId, fromDate, toDate);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load product wise outlet coverage data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetCoveredNonCoveredProvider(int? programId, int? areaOfficeId, int? programOfficerId, DateTime? fromDate, DateTime? toDate, string? selectedProductKeys)
        {
            try
            {
                var data = _repository.GetCoveredNonCoveredProvider(programId, areaOfficeId, programOfficerId, fromDate, toDate, selectedProductKeys);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load covered vs non-covered outlet data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramPOFOAreaWiseVisitedAndNonVisitedProvider(int? programId, int? areaOfficeId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var data = _repository.GetProgramPOFOAreaWiseVisitedAndNonVisitedProvider(programId, areaOfficeId, fromDate, toDate);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program officer visit data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetFcLarcVisitNonVisitAnalysis(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var data = _repository.GetFcLarcVisitNonVisitAnalysis(fromDate, toDate);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load FC-LARC visit vs non-visit data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetBasicRefresherTrainingCount(int? programId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var data = _repository.GetBasicRefresherTrainingCount(programId, fromDate, toDate);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load basic vs refresher training data.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetMaaSamabeshSummary(int? areaOfficeId, int? financialYearId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var data = _repository.GetMaaSamabeshSummary(areaOfficeId, financialYearId, fromDate, toDate);
                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Maa Samabesh summary data.", new List<string> { ex.Message });
            }
        }
    }
}
