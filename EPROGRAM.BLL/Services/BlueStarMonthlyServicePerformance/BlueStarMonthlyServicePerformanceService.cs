using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.BlueStarMonthlyServicePerformance;
using EPROGRAM.DAL.Interfaces.BlueStarMonthlyServicePerformance;
using EPROGRAM.DAO.Entities.BlueStarMonthlyServicePerformance;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.BlueStarMonthlyServicePerformance
{
    public class BlueStarMonthlyServicePerformanceService : IBlueStarMonthlyServicePerformanceService
    {
        private readonly IBlueStarMonthlyServicePerformanceRepository _repo;

        public BlueStarMonthlyServicePerformanceService(IBlueStarMonthlyServicePerformanceRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetList()
        {
            try
            {
                var (rows, total) = _repo.GetList();
                return Response.Ok(new
                {
                    Items = rows,
                    TotalCount = total
                });
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Blue Star monthly service performance list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramCodeLookup()
        {
            try
            {
                return Response.Ok(_repo.GetProgramCodeLookup());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program code lookup.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveExcelUpload(List<BlueStarMonthlyServicePerformanceUploadRowDao> rows)
        {
            if (rows == null || rows.Count == 0)
                return Response.Fail("No rows found to save.");

            try
            {
                bool ok = _repo.SaveExcelUpload(rows, out int insertedCount);
                if (!ok)
                    return Response.Fail("Failed to save monthly service performance rows.");

                return Response.Ok(new
                {
                    InsertedCount = insertedCount
                }, "Monthly service performance rows saved successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save monthly service performance rows.", new List<string> { ex.Message });
            }
        }
    }
}
