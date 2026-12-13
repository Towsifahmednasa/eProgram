using EPROGRAM.BLL.Interfaces.Provider;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAL.Repositories.Provider;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.Provider
{
    public class ProviderMasterService : IProviderMasterService
    {
        private readonly ProviderMasterRepository _repo;

        public ProviderMasterService(ProviderMasterRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            bool? isActive,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? loginUserId,
            int pageNo = 1,
            int pageSize = 10,
            bool isExport = false,
            string? searchText = null,
            DateTime? approvalFromDate = null,
            DateTime? approvalToDate = null)
        {
            try
            {
                var (rows, total) = _repo.GetList(
                    programId,
                    thanaId,
                    districtId,
                    divisionId,
                    fromDate,
                    toDate,
                    isActive,
                    userId,
                    divisionalOfficeId,
                    regionalOfficeId,
                    areaOfficeId,
                    loginUserId,
                    pageNo,
                    pageSize,
                    isExport,
                    searchText,
                    approvalFromDate,
                    approvalToDate
                );

                return Response.Ok(new
                {
                    Items = rows,
                    TotalCount = total
                });
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load providers.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveExcelUpload(List<ProviderUploadRowDao> rows, int currentUserId)
        {
            if (rows == null || rows.Count == 0)
                return Response.Fail("No provider rows to save.");

            try
            {
                var mobileList = rows
                    .Select(x => (x.MobileNo ?? string.Empty).Trim())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var codeList = rows
                    .Select(x => (x.ProviderCode ?? string.Empty).Trim())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var existing = _repo.GetExistingMobilesAndCodes(mobileList, codeList);
                if (existing.Mobiles.Count > 0 || existing.ProviderCodes.Count > 0)
                {
                    var parts = new List<string>();
                    if (existing.Mobiles.Count > 0)
                        parts.Add("Duplicate MobileNo already exists: " + string.Join(", ", existing.Mobiles));
                    if (existing.ProviderCodes.Count > 0)
                        parts.Add("Duplicate ProviderCode already exists: " + string.Join(", ", existing.ProviderCodes));

                    return Response.Fail(string.Join(" | ", parts));
                }

                bool ok = _repo.SaveExcelUpload(rows, currentUserId, out int insertedCount);
                if (!ok)
                    return Response.Fail("Failed to save providers.");

                return Response.Ok(
                    new
                    {
                        InsertedCount = insertedCount
                    },
                    "Providers saved successfully."
                );
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save providers.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int providerId)
        {
            if (providerId <= 0)
                return Response.Fail("Invalid provider id.");

            try
            {
                var item = _repo.GetById(providerId);
                if (item == null)
                    return Response.Fail("Provider not found.");

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetThanaDDL()
        {
            try
            {
                return Response.Ok(_repo.GetThanaDDL());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load thana list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramDDL(int? loginUserId)
        {
            try
            {
                return Response.Ok(_repo.GetProgramDDL(loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId)
        {
            try
            {
                return Response.Ok(_repo.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load user list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetPermittedDropdowns(int? loginUserId)
        {
            try
            {
                return Response.Ok(_repo.GetPermittedDropdowns(loginUserId));
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load permitted filters.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetDoctorTypeDDL()
        {
            try
            {
                return Response.Ok(_repo.GetDoctorTypeDDL());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load doctor type list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse UpdateProviderMaster(ProviderMasterUpdateDao model, int currentUserId)
        {
            if (model == null || model.ProviderId <= 0)
                return Response.Fail("Invalid provider data.");

            try
            {
                bool ok = _repo.UpdateProviderMaster(model, currentUserId);
                if (!ok)
                    return Response.Fail("Failed to update provider.");

                return Response.Ok(true, "Provider updated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to update provider.", new List<string> { ex.Message });
            }
        }

        public BaseResponse UpdateExcelUpload(List<ProviderUploadRowDao> rows, int currentUserId)
        {
            if (rows == null || rows.Count == 0)
                return Response.Fail("No provider rows to update.");

            try
            {
                var invalidRows = rows
                    .Select((x, idx) => new { Row = x, RowNo = idx + 1 })
                    .Where(x => string.IsNullOrWhiteSpace(x.Row.ProviderCode))
                    .Select(x => x.RowNo)
                    .ToList();

                if (invalidRows.Count > 0)
                    return Response.Fail("ProviderCode is required in row(s): " + string.Join(", ", invalidRows));

                var invalidProgramRows = rows
                    .Select((x, idx) => new { Row = x, RowNo = idx + 1 })
                    .Where(x => string.IsNullOrWhiteSpace(x.Row.ProgramCode))
                    .Select(x => x.RowNo)
                    .ToList();

                if (invalidProgramRows.Count > 0)
                    return Response.Fail("ProgramCode is required in row(s): " + string.Join(", ", invalidProgramRows));

                bool ok = _repo.UpdateExcelUpload(rows, currentUserId, out int updatedCount);
                if (!ok)
                    return Response.Fail("Failed to update providers.");

                return Response.Ok(
                    new
                    {
                        UpdatedCount = updatedCount
                    },
                    "Providers updated successfully."
                );
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to update providers.", new List<string> { ex.Message });
            }
        }
    }
}
