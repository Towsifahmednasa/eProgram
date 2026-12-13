using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.ProviderVisitReport;
using EPROGRAM.DAL.Interfaces.ProviderVisitReport;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.ChecklistResponse;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAO.Entities.ProviderVisitReport;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.ProviderVisitReport
{
    public class ProviderVisitReportService : IProviderVisitReportService
    {
        private readonly IProviderVisitReportRepository _repo;

        public ProviderVisitReportService(IProviderVisitReportRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public BaseResponse GetReportList(ProviderVisitReportFilterDao filter, int? loginUserId)
        {
            try
            {
                var list = _repo.GetReportList(filter, loginUserId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider visit report: " + ex.Message);
            }
        }

        public BaseResponse GetSetQuestions(int? setId)
        {
            try
            {
                var list = _repo.GetSetQuestions(setId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load set questions: " + ex.Message);
            }
        }

        public BaseResponse GetPrograms()
        {
            try
            {
                var list = _repo.GetPrograms();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load programs: " + ex.Message);
            }
        }

        public BaseResponse GetSets(int? programId)
        {
            try
            {
                var list = _repo.GetSets(programId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load checklist sets: " + ex.Message);
            }
        }

        public BaseResponse GetUsers(int? programId, int? areaOfficeId, int? loginUserId)
        {
            try
            {
                var list = _repo.GetUsers(programId, areaOfficeId, loginUserId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load users: " + ex.Message);
            }
        }
    }
}
