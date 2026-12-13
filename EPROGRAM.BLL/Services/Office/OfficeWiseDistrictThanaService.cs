using EPROGRAM.BLL.Interfaces.Office;
using EPROGRAM.BLL.Validators.Office;
using EPROGRAM.DAL.Repositories.Office;
using EPROGRAM.DAO.Entities.Office;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.Office
{
    public class OfficeWiseDistrictThanaService : IOfficeWiseDistrictThana
    {
        private readonly AreaOfficeWiseDistrictThanaMasterRepository _masterRepo;
        private readonly AreaOfficeWiseDistrictThanaDetailRepository _detailRepo;

        public OfficeWiseDistrictThanaService(
            AreaOfficeWiseDistrictThanaMasterRepository masterRepo,
            AreaOfficeWiseDistrictThanaDetailRepository detailRepo)
        {
            _masterRepo = masterRepo;
            _detailRepo = detailRepo;
        }

        public BaseResponse GetAll(bool onlyActive)
        {
            try
            {
                var list = _masterRepo.GetAll(onlyActive);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load mappings.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int masterId)
        {
            try
            {
                var header = _masterRepo.GetById(masterId);
                if (header == null)
                    return Response.Fail("Mapping not found.");

                header.Details = _detailRepo.GetByMaster(masterId);
                return Response.Ok(header);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load mapping.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByAreaOffice(int areaOfficeId)
        {
            try
            {
                var header = _masterRepo.GetByAreaOffice(areaOfficeId);
                if (header == null)
                    return Response.Fail("Mapping not found.");

                return Response.Ok(header);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load mapping.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveWithDetails(AreaOfficeWiseDistrictThanaMasterDao model, int currentUserId)
        {
            try
            {
                var validator = new AreaOfficeWiseDistrictThanaValidator();
                var result = validator.Validate(model);

                if (!result.IsValid)
                {
                    var errors = result.Errors
                        .Select(e => e.ErrorMessage)
                        .Distinct()
                        .ToList();

                    return Response.Fail("Validation failed.", errors);
                }
                var thanaIds = (model.Details ?? new List<AreaOfficeWiseDistrictThanaDetailDao>())
                    .Where(d => d.ThanaId.HasValue && d.ThanaId.Value > 0)
                    .Select(d => d.ThanaId.Value)
                    .Distinct()
                    .ToList();

                if (model.AreaOfficeId > 0 && thanaIds.Count > 0)
                {
                    string thanaCsv = string.Join(",", thanaIds);
                    var duplicates = _masterRepo.GetDuplicateThanas(
                        model.AreaOfficeId,
                        thanaCsv,
                        model.AreaOfficeWiseDistrictThanaMasterId);

                    if (duplicates != null && duplicates.Count > 0)
                    {
                        var names = duplicates
                            .Select(x =>
                            {
                                var thana = (x.ThanaName ?? "").Trim();
                                var area = (x.AreaOfficeName ?? "").Trim();
                                return string.IsNullOrWhiteSpace(area)
                                    ? thana
                                    : $"{thana} ({area})";
                            })
                            .Where(x => !string.IsNullOrWhiteSpace(x))
                            .Distinct()
                            .ToList();

                        string dupMsg = names.Count > 0
                            ? "Not possible. Already mapped thana: " + string.Join(", ", names)
                            : "Not possible. Thana already mapped.";

                        return Response.Fail(dupMsg, new List<string> { dupMsg });
                    }
                }

                bool isNew = model.AreaOfficeWiseDistrictThanaMasterId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _masterRepo.Insert(model);
                    model.AreaOfficeWiseDistrictThanaMasterId = newId;
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _masterRepo.Update(model);
                    if (!ok)
                        return Response.Fail("Update failed.");
                }

                //_detailRepo.DeleteByMaster(model.AreaOfficeWiseDistrictThanaMasterId);

                foreach (var d in model.Details)
                {
                    d.AreaOfficeWiseDistrictThanaMasterId =
                        model.AreaOfficeWiseDistrictThanaMasterId;
                    _detailRepo.InsertDetail(d);
                }

                string msg = isNew
                    ? "Mapping created successfully."
                    : "Mapping updated successfully.";

                return Response.Ok(model, msg);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save mapping.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse SoftDelete(int masterId, int currentUserId)
        {
            try
            {
                bool ok = _masterRepo.SoftDelete(masterId, currentUserId);
                if (!ok)
                    return Response.Fail("Delete failed.");

                return Response.Ok(true, "Mapping deleted successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete mapping.",
                    new List<string> { ex.Message });
            }
        }
    }
}
