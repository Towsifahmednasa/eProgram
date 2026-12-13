using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.GSPExcelDataUploadForDashboard;
using EPROGRAM.DAL.Interfaces.GSPExcelDataUploadForDashboard;
using EPROGRAM.DAO.Entities.GSPExcelDataUploadForDashboard;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.GSPExcelDataUploadForDashboard
{
    public class GSPExcelDataUploadForDashboardService : IGSPExcelDataUploadForDashboardService
    {
        private readonly IGSPExcelDataUploadForDashboardRepository _repo;

        public GSPExcelDataUploadForDashboardService(IGSPExcelDataUploadForDashboardRepository repo)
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
                return Response.Fail("Failed to load GSP excel dashboard list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveExcelUpload(List<GSPExcelDataUploadForDashboardUploadRowDao> rows, int? entryBy)
        {
            if (rows == null || rows.Count == 0)
                return Response.Fail("No rows found to save.");

            try
            {
                var saveRows = new List<GSPExcelDataUploadForDashboardSaveRowDao>();

                for (int i = 0; i < rows.Count; i++)
                {
                    var row = rows[i];
                    saveRows.Add(new GSPExcelDataUploadForDashboardSaveRowDao
                    {
                        Project = row.ProjectName,
                        ReportingMonth = row.ReportingMonth,
                        TotalProvider = row.TotalProvider,
                        Tuberculosis = row.Tuberculosis,
                        Pregnancy = row.Pregnancy,
                        GMP = row.GMP,
                        LAPMReferred = row.LAPMReferred
                    });
                }

                bool ok = _repo.SaveExcelUpload(saveRows, entryBy, out int insertedCount);
                if (!ok)
                    return Response.Fail("Failed to save GSP excel dashboard rows.");

                return Response.Ok(new
                {
                    InsertedCount = insertedCount
                }, "GSP excel dashboard rows saved successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save GSP excel dashboard rows.", new List<string> { ex.Message });
            }
        }
    }
}
