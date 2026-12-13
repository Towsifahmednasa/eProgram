using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.MessagingStatusTelejiggasha;
using EPROGRAM.DAL.Repositories.MessagingStatusTelejiggasha;
using EPROGRAM.DAO.Entities.MessagingStatusTelejiggasha;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.MessagingStatusTelejiggasha
{
    public class MessagingStatusTelejiggashaService : IMessagingStatusTelejiggasha
    {
        private readonly MessagingStatusTelejiggashaRepository _repo;

        public MessagingStatusTelejiggashaService(MessagingStatusTelejiggashaRepository repo)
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
                return Response.Fail("Failed to load Messaging Status Telejiggasha list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramShortNameLookup()
        {
            try
            {
                return Response.Ok(_repo.GetProgramShortNameLookup());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program short name lookup.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetTypeOfSMSLookup()
        {
            try
            {
                return Response.Ok(_repo.GetTypeOfSMSLookup());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Type Of SMS lookup.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetMonthLookup()
        {
            try
            {
                return Response.Ok(_repo.GetMonthLookup());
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
                return Response.Ok(_repo.GetYearLookup());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load year lookup.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveExcelUpload(List<MessagingStatusTelejiggashaUploadRowDao> rows, int currentUserId)
        {
            if (rows == null || rows.Count == 0)
                return Response.Fail("No Messaging Status Telejiggasha rows to save.");

            try
            {
                var validationErrors = ValidateUploadRows(rows);
                if (validationErrors.Count > 0)
                    return Response.Fail("Invalid Messaging Status Telejiggasha rows found.", validationErrors);

                bool ok = _repo.SaveExcelUpload(rows, currentUserId, out int insertedCount);
                if (!ok)
                    return Response.Fail("Failed to save Messaging Status Telejiggasha rows.");

                return Response.Ok(new { InsertedCount = insertedCount }, "Messaging Status Telejiggasha rows saved successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save Messaging Status Telejiggasha rows.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Update(MessagingStatusTelejiggashaUpdateRowDao row, int currentUserId)
        {
            if (row == null || row.MessagingStatusTelejiggashaId <= 0)
                return Response.Fail("Invalid Messaging Status Telejiggasha row.");

            try
            {
                var validationErrors = ValidateRow(row.Year, row.MonthName, row.ProgramName, row.MessageCount, "Edit");
                if (validationErrors.Count > 0)
                    return Response.Fail("Invalid Messaging Status Telejiggasha row found.", validationErrors);

                bool ok = _repo.Update(row, currentUserId, out int affectedRows);
                if (!ok || affectedRows <= 0)
                    return Response.Fail("Failed to update Messaging Status Telejiggasha row.");

                return Response.Ok(new { AffectedRows = affectedRows }, "Messaging Status Telejiggasha row updated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to update Messaging Status Telejiggasha row.", new List<string> { ex.Message });
            }
        }

        private List<string> ValidateUploadRows(List<MessagingStatusTelejiggashaUploadRowDao> rows)
        {
            var errors = new List<string>();

            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                int excelRowNo = i + 2;
                errors.AddRange(ValidateRow(row.Year, row.MonthName, row.ProgramName, row.MessageCount, $"Row {excelRowNo}"));
            }

            return errors;
        }

        private List<string> ValidateRow(string year, string monthName, string programName, string messageCount, string prefix)
        {
            var errors = new List<string>();
            var networkSet = new HashSet<string>(_repo.GetProgramShortNameLookup().Select(Normalize), StringComparer.OrdinalIgnoreCase);
            var monthSet = new HashSet<string>(_repo.GetMonthLookup().Select(Normalize), StringComparer.OrdinalIgnoreCase);
            var yearSet = new HashSet<string>(_repo.GetYearLookup().Select(Normalize), StringComparer.OrdinalIgnoreCase);

            if (!yearSet.Contains(Normalize(year)))
                errors.Add($"{prefix}: Year is invalid.");

            if (!monthSet.Contains(Normalize(monthName)))
                errors.Add($"{prefix}: Month is invalid.");

            if (!networkSet.Contains(Normalize(programName)))
                errors.Add($"{prefix}: Network Name is invalid.");

            if (!int.TryParse((messageCount ?? string.Empty).Trim(), out int count) || count <= 0)
                errors.Add($"{prefix}: Count must be a positive whole number.");

            return errors;
        }

        private static string Normalize(string? value)
        {
            return (value ?? string.Empty).Trim();
        }
    }
}
