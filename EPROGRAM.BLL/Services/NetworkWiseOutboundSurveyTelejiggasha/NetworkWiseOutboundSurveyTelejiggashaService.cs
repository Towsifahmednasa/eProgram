using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.NetworkWiseOutboundSurveyTelejiggasha;
using EPROGRAM.DAL.Repositories.NetworkWiseOutboundSurveyTelejiggasha;
using EPROGRAM.DAO.Entities.NetworkWiseOutboundSurveyTelejiggasha;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.NetworkWiseOutboundSurveyTelejiggasha
{
    public class NetworkWiseOutboundSurveyTelejiggashaService : INetworkWiseOutboundSurveyTelejiggasha
    {
        private readonly NetworkWiseOutboundSurveyTelejiggashaRepository _repo;

        public NetworkWiseOutboundSurveyTelejiggashaService(NetworkWiseOutboundSurveyTelejiggashaRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetList()
        {
            try
            {
                var (rows, total) = _repo.GetList();
                return Response.Ok(new { Items = rows, TotalCount = total });
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Network Wise Outbound Survey Telejiggasha list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveExcelUpload(List<NetworkWiseOutboundSurveyTelejiggashaUploadRowDao> rows, int currentUserId)
        {
            if (rows == null || rows.Count == 0)
                return Response.Fail("No Network Wise Outbound Survey Telejiggasha rows to save.");

            try
            {
                bool ok = _repo.SaveExcelUpload(rows, currentUserId, out int insertedCount);
                if (!ok)
                    return Response.Fail("Failed to save Network Wise Outbound Survey Telejiggasha rows.");

                return Response.Ok(new { InsertedCount = insertedCount }, "Network Wise Outbound Survey Telejiggasha rows saved successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save Network Wise Outbound Survey Telejiggasha rows.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Update(NetworkWiseOutboundSurveyTelejiggashaListRowDao model, int currentUserId)
        {
            if (model == null || model.NetworkWiseOutboundSurveyId <= 0)
                return Response.Fail("Invalid Network Wise Outbound Survey record to update.");

            try
            {
                bool ok = _repo.Update(model, currentUserId);
                if (!ok)
                    return Response.Fail("Failed to update Network Wise Outbound Survey Telejiggasha record.");

                return Response.Ok(true, "Network Wise Outbound Survey Telejiggasha record updated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to update Network Wise Outbound Survey Telejiggasha record.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetNetworkLookup()
        {
            try
            {
                var networks = _repo.GetNetworkLookup();
                return Response.Ok(networks);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load network lookup.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetMonthLookup()
        {
            try
            {
                var months = _repo.GetMonthLookup();
                return Response.Ok(months);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load month lookup.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetYearLookup()
        {
            try
            {
                var years = _repo.GetYearLookup();
                return Response.Ok(years);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load year lookup.", new List<string> { ex.Message });
            }
        }
    }
}
