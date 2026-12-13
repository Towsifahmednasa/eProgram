using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.Provider
{
    public class ProviderDropoutRequestService : IProviderDropoutRequestService
    {
        private readonly ProviderDropoutRequestRepository _repo;

        public ProviderDropoutRequestService(ProviderDropoutRequestRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetProgramDDL(int? loginUserId)
        {
            try
            {
                return Response.Ok(_repo.GetProgramDDL(loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load programs.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetDropoutReasonDDL()
        {
            try
            {
                return Response.Ok(_repo.GetDropoutReasonDDL());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load dropout reasons.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetList(
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            string? approvalStatus,
            DateTime? fromDate,
            DateTime? toDate,
            int? loginUserId,
            int? dropoutReasonId = null)
        {
            try
            {
                var (rows, total) = _repo.GetList(
                    programId,
                    userId,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    divisionId,
                    districtId,
                    thanaId,
                    approvalStatus,
                    fromDate,
                    toDate,
                    loginUserId,
                    dropoutReasonId);

                return Response.Ok(new
                {
                    Items = rows,
                    TotalCount = total
                });
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider dropout requests.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramWiseUsers(int? programId, int? areaOfficeId, int? loginUserId)
        {
            try
            {
                return Response.Ok(_repo.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load users.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetPermittedDropdowns(int? loginUserId)
        {
            try
            {
                return Response.Ok(new ProviderMasterRepository().GetPermittedDropdowns(loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load permitted filters.", new List<string> { ex.Message });
            }
        }

        //public BaseResponse GetApproverDetails(int dropoutRequestId)
        //{
        //    try
        //    {
        //        DataTable dt = _repo.GetApproverDetails(dropoutRequestId);
        //
        //        var columns = new List<string>();
        //        var rows = new List<List<object?>>();
        //
        //        foreach (DataColumn col in dt.Columns)
        //        {
        //            columns.Add(col.ColumnName);
        //        }
        //
        //        foreach (DataRow row in dt.Rows)
        //        {
        //            var values = new List<object?>();
        //            foreach (DataColumn col in dt.Columns)
        //            {
        //                var value = row[col];
        //                values.Add(value == DBNull.Value ? null : value);
        //            }
        //            rows.Add(values);
        //        }
        //
        //        return Response.Ok(new
        //        {
        //            Columns = columns,
        //            Rows = rows
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Response.Fail("Failed to load approver details.", new List<string> { ex.Message });
        //    }
        //}
   
    }
}
