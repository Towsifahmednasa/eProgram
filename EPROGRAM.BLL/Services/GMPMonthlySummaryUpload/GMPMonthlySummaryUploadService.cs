using System;
using System.Collections.Generic;
using System.Globalization;
using EPROGRAM.BLL.Interfaces.GMPMonthlySummaryUpload;
using EPROGRAM.DAL.Repositories.GMPMonthlySummaryUpload;
using EPROGRAM.DAO.Entities.GMPMonthlySummaryUpload;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.GMPMonthlySummaryUpload
{
    public class GMPMonthlySummaryUploadService : IGMPMonthlySummaryUploadService
    {
        private readonly GMPMonthlySummaryUploadRepository _repo;

        public GMPMonthlySummaryUploadService(GMPMonthlySummaryUploadRepository repo)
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
                return Response.Fail("Failed to load GMP monthly summary list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveExcelUpload(List<GMPMonthlySummaryUploadRowDao> rows, int? userId)
        {
            if (rows == null || rows.Count == 0)
                return Response.Fail("No rows found to save.");

            try
            {
                var errors = new List<string>();
                var saveRows = new List<GMPMonthlySummarySaveRowDao>();

                for (int i = 0; i < rows.Count; i++)
                {
                    var row = rows[i];
                    int rowNo = i + 1;

                    if (!row.ReportYear.HasValue || row.ReportYear.Value < 1900 || row.ReportYear.Value > 2100)
                        errors.Add("Row " + rowNo + ": Invalid Report Year.");

                    string monthName = (row.MonthName ?? string.Empty).Trim();
                    if (!DateTime.TryParseExact(monthName, new[] { "MMM", "MMMM" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime monthDate))
                        errors.Add("Row " + rowNo + ": Invalid Month Name.");

                    if (row.TotalGMPServices.HasValue && row.TotalGMPServices.Value < 0)
                        errors.Add("Row " + rowNo + ": Total GMP Services cannot be negative.");

                    if (row.TotalMalnourished.HasValue && row.TotalMalnourished.Value < 0)
                        errors.Add("Row " + rowNo + ": Total Malnourished cannot be negative.");

                    saveRows.Add(new GMPMonthlySummarySaveRowDao
                    {
                        ReportYear = row.ReportYear,
                        MonthName = monthDate == default ? monthName : monthDate.ToString("MMMM", CultureInfo.InvariantCulture),
                        TotalGMPServices = row.TotalGMPServices,
                        TotalMalnourished = row.TotalMalnourished
                    });
                }

                if (errors.Count > 0)
                    return Response.Fail("Failed to validate one or more rows.", errors);

                bool ok = _repo.SaveExcelUpload(saveRows, userId, out int savedCount);
                if (!ok)
                    return Response.Fail("Failed to save GMP monthly summary rows.");

                return Response.Ok(new
                {
                    SavedCount = savedCount
                }, "GMP monthly summary rows saved successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save GMP monthly summary rows.", new List<string> { ex.Message });
            }
        }
    }
}
