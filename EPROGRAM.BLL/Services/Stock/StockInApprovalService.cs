using EPROGRAM.BLL.Interfaces.StockIn;
using EPROGRAM.DAL.Repositories.StockIn;
using EPROGRAM.DAO.Entities.StockIn;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Services.StockIn
{
    public class StockInApprovalService : IStockInApprovalService
    {
        private readonly StockInApprovalRepository _repo;

        public StockInApprovalService(StockInApprovalRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetPendingList(int? status)
        {
            try
            {
                var list = _repo.GetPendingList(status);
                return Response.Ok(list, "Records loaded successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load approval list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetDetails(int stockMasterId)
        {
            try
            {
                if (stockMasterId <= 0)
                {
                    return Response.Fail("Invalid Stock In identifier.", new List<string> { "StockMasterId must be greater than 0." });
                }

                var details = _repo.GetDetails(stockMasterId);
                return Response.Ok(details, "Stock In details loaded.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load details.", new List<string> { ex.Message });
            }
        }

        public BaseResponse ProcessAction(int stockMasterId, int userId, string action, string? remarks)
        {
            try
            {
                if (stockMasterId <= 0)
                {
                    return Response.Fail("Invalid Stock In identifier.");
                }

                if (string.IsNullOrWhiteSpace(action) || 
                    (!action.Equals("Approve", StringComparison.OrdinalIgnoreCase) && 
                     !action.Equals("Reject", StringComparison.OrdinalIgnoreCase)))
                {
                    return Response.Fail("Invalid action. Must be Approve or Reject.");
                }

                if (action.Equals("Reject", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(remarks))
                {
                    return Response.Fail("Remarks are mandatory when rejecting a stock in.");
                }

                var (success, message) = _repo.ProcessAction(stockMasterId, userId, action, remarks);
                if (!success)
                {
                    return Response.Fail(message);
                }

                return Response.Ok(true, message);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to process approval action.", new List<string> { ex.Message });
            }
        }
    }
}
