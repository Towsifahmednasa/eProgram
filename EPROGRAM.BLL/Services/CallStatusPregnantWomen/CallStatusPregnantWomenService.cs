using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.CallStatusPregnantWomen;
using EPROGRAM.DAL.Repositories.CallStatusPregnantWomen;
using EPROGRAM.DAO.Entities.CallStatusPregnantWomen;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.CallStatusPregnantWomen
{
    public class CallStatusPregnantWomenService : ICallStatusPregnantWomen
    {
        private readonly CallStatusPregnantWomenRepository _repo;

        public CallStatusPregnantWomenService(CallStatusPregnantWomenRepository repo)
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
                return Response.Fail("Failed to load Call Status Pregnant Women list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveExcelUpload(List<CallStatusPregnantWomenUploadRowDao> rows, int currentUserId)
        {
            if (rows == null || rows.Count == 0)
                return Response.Fail("No Call Status Pregnant Women rows to save.");

            try
            {
                bool ok = _repo.SaveExcelUpload(rows, currentUserId, out int insertedCount);
                if (!ok)
                    return Response.Fail("Failed to save Call Status Pregnant Women rows.");

                return Response.Ok(new { InsertedCount = insertedCount }, "Call Status Pregnant Women rows saved successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save Call Status Pregnant Women rows.", new List<string> { ex.Message });
            }
        }

        public List<string> GetMonthLookup()
        {
            return _repo.GetMonthLookup();
        }

        public List<string> GetYearLookup()
        {
            return _repo.GetYearLookup();
        }
    }
}
