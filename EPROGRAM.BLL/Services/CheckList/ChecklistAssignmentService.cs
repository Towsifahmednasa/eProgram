using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.Checklist;
using EPROGRAM.BLL.Validators.CheckList;
using EPROGRAM.DAL.Repositories.CheckList;
using EPROGRAM.DAO.Entities.CheckList;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.CheckList
{
    public class ChecklistAssignmentService : IChecklistAssignmentService
    {
        private readonly ChecklistAssignmentRepository _repo;
        private readonly ChecklistAssignmentValidator _validator;

        public ChecklistAssignmentService()
        {
            _repo = new ChecklistAssignmentRepository();
            _validator = new ChecklistAssignmentValidator();
        }

        public BaseResponse GetAll()
        {
            try
            {
                var list = _repo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load checklist assignment list.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetEditDataBySetId(int setId)
        {
            try
            {
                if (setId <= 0)
                {
                    return Response.Fail("Invalid checklist set id.");
                }

                var repoData = _repo.GetEditDataBySetId(setId);
                if (repoData != null && repoData.SetId > 0)
                {
                    return Response.Ok(repoData);
                }

                var all = _repo.GetAll();
                var row = all.FirstOrDefault(x => x.SetId == setId);
                if (row == null)
                {
                    return Response.Fail("Checklist assignment not found.");
                }

                var data = new ChecklistAssignmentEditDao
                {
                    SetId = row.SetId,
                    ProgramIds = ParseCsvInts(row.ProgramIdsCsv),
                    IsActive = row.IsActive
                };

                return Response.Ok(data);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load checklist assignment.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramsBySetId(int setId)
        {
            try
            {
                if (setId <= 0)
                {
                    return Response.Fail("Invalid checklist set id.");
                }

                var list = _repo.GetProgramsBySetId(setId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load assigned programs.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse DeleteBySetProgram(int setId, int programId, int currentUserId)
        {
            try
            {
                if (setId <= 0 || programId <= 0)
                {
                    return Response.Fail("Invalid checklist set or program.");
                }

                bool ok = _repo.DeleteBySetProgram(setId, programId, currentUserId);

                if (!ok)
                    return Response.Fail("Delete failed.");

                return Response.Ok<bool>(true, "Assignment deleted.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete assignment.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveForSet(int setId, List<int> programIds, bool isActive, int currentUserId)
        {
            try
            {
                if (setId <= 0)
                    return Response.Fail("Checklist Set is required.");

                programIds ??= new List<int>();
                programIds = programIds.Where(x => x > 0).Distinct().ToList();

                if (programIds.Count == 0)
                    return Response.Fail("Please select at least one program / program type.");

                bool ok = _repo.UpdateForSet(setId, programIds, isActive, currentUserId);

                if (!ok)
                    return Response.Fail("Nothing was saved.");

                return Response.Ok<bool>(true, "Checklist assignment updated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to update checklist assignment.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveAll(List<ChecklistAssignmentMapDao> mappings, int currentUserId)
        {
            try
            {
                mappings ??= new List<ChecklistAssignmentMapDao>();

                // 1) FluentValidation
                var validation = _validator.Validate(mappings);
                if (!validation.IsValid)
                {
                    var errors = validation.Errors
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return Response.Fail("Validation failed.", errors);
                }

                // 2) Basic sanity + remove duplicates
                mappings = mappings
                    .Where(m => m.SetId > 0 && m.ProgramId > 0)
                    .Distinct(new MapComparer())
                    .ToList();

                if (mappings.Count == 0)
                    return Response.Fail("No valid mapping rows.");

                // 3) Save
                bool ok = _repo.SaveAll(mappings, currentUserId);

                if (!ok)
                    return Response.Fail("Nothing was saved.");

                // ✅ Explicit generic argument so compiler is happy
                return Response.Ok<bool>(true, "Checklist assignment saved successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save checklist assignment.",
                    new List<string> { ex.Message });
            }
        }

        private class MapComparer : IEqualityComparer<ChecklistAssignmentMapDao>
        {
            public bool Equals(ChecklistAssignmentMapDao x, ChecklistAssignmentMapDao y)
                => x.SetId == y.SetId && x.ProgramId == y.ProgramId;

            public int GetHashCode(ChecklistAssignmentMapDao obj)
                => (obj.SetId, obj.ProgramId).GetHashCode();
        }

        private static List<int> ParseCsvInts(string csv)
        {
            var list = new List<int>();
            if (string.IsNullOrWhiteSpace(csv)) return list;

            var parts = csv.Split(',');
            foreach (var p in parts)
            {
                if (int.TryParse(p.Trim(), out int id) && id > 0)
                {
                    list.Add(id);
                }
            }

            return list;
        }

    }
}
