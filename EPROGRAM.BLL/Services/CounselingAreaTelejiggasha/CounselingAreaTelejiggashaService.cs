using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.CounselingAreaTelejiggasha;
using EPROGRAM.DAL.Repositories.CounselingAreaTelejiggasha;
using EPROGRAM.DAO.Entities.CounselingAreaTelejiggasha;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.CounselingAreaTelejiggasha
{
    public class CounselingAreaTelejiggashaService : ICounselingAreaTelejiggasha
    {
        private readonly CounselingAreaTelejiggashaRepository _repo;

        public CounselingAreaTelejiggashaService(CounselingAreaTelejiggashaRepository repo)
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
                return Response.Fail("Failed to load Counseling Area Telejiggasha list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetCounselingAreaLookup()
        {
            try
            {
                return Response.Ok(_repo.GetCounselingAreaLookup());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Counseling Area lookup.", new List<string> { ex.Message });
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

        public BaseResponse SaveExcelUpload(List<CounselingAreaTelejiggashaUploadRowDao> rows, int currentUserId)
        {
            if (rows == null || rows.Count == 0)
                return Response.Fail("No Counseling Area Telejiggasha rows to save.");

            try
            {
                var validationErrors = ValidateUploadRows(rows);
                if (validationErrors.Count > 0)
                    return Response.Fail("Invalid Counseling Area Telejiggasha rows found.", validationErrors);

                bool ok = _repo.SaveExcelUpload(rows, currentUserId, out int insertedCount);
                if (!ok)
                    return Response.Fail("Failed to save Counseling Area Telejiggasha rows.");

                return Response.Ok(new { InsertedCount = insertedCount }, "Counseling Area Telejiggasha rows saved successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save Counseling Area Telejiggasha rows.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Update(CounselingAreaTelejiggashaUpdateRowDao row, int currentUserId)
        {
            if (row == null || row.CounselingAreaTelejiggashaId <= 0)
                return Response.Fail("Invalid Counseling Area Telejiggasha row.");

            try
            {
                var validationErrors = ValidateRow(row.Year, row.MonthName, row.CounselingCount, "Edit");
                if (validationErrors.Count > 0)
                    return Response.Fail("Invalid Counseling Area Telejiggasha row found.", validationErrors);

                bool ok = _repo.Update(row, currentUserId, out int affectedRows);
                if (!ok || affectedRows <= 0)
                    return Response.Fail("Failed to update Counseling Area Telejiggasha row.");

                return Response.Ok(new { AffectedRows = affectedRows }, "Counseling Area Telejiggasha row updated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to update Counseling Area Telejiggasha row.", new List<string> { ex.Message });
            }
        }

        private List<string> ValidateUploadRows(List<CounselingAreaTelejiggashaUploadRowDao> rows)
        {
            var errors = new List<string>();
            var monthSet = new HashSet<string>(_repo.GetMonthLookup().ConvertAll(Normalize), StringComparer.OrdinalIgnoreCase);
            var yearSet = new HashSet<string>(_repo.GetYearLookup().ConvertAll(Normalize), StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                int excelRowNo = i + 2;

                errors.AddRange(ValidateRow(row.Year, row.MonthName, row.CounselingCount, $"Row {excelRowNo}", yearSet, monthSet));
            }

            return errors;
        }

        private List<string> ValidateRow(string year, string monthName, string counselingCount, string prefix)
        {
            var monthSet = new HashSet<string>(_repo.GetMonthLookup().ConvertAll(Normalize), StringComparer.OrdinalIgnoreCase);
            var yearSet = new HashSet<string>(_repo.GetYearLookup().ConvertAll(Normalize), StringComparer.OrdinalIgnoreCase);
            return ValidateRow(year, monthName, counselingCount, prefix, yearSet, monthSet);
        }

        private static List<string> ValidateRow(string year, string monthName, string counselingCount, string prefix, HashSet<string> yearSet, HashSet<string> monthSet)
        {
            var errors = new List<string>();

            if (!yearSet.Contains(Normalize(year)))
                errors.Add($"{prefix}: Year is invalid.");

            if (!monthSet.Contains(Normalize(monthName)))
                errors.Add($"{prefix}: Month is invalid.");

            if (!int.TryParse((counselingCount ?? string.Empty).Trim(), out int count) || count <= 0)
                errors.Add($"{prefix}: Count must be a positive whole number.");

            return errors;
        }

        private static string Normalize(string? value)
        {
            return (value ?? string.Empty).Trim();
        }
    }
}
