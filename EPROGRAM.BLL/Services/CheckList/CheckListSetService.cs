using EPROGRAM.BLL.Interfaces.Checklist;
using EPROGRAM.BLL.Validators.CheckList;
using EPROGRAM.DAL.Repositories.CheckList;
using EPROGRAM.DAO.Entities.CheckList;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.CheckList
{
    public class CheckListSetService : ICheckListSetService
    {
        private readonly CheckListSetRepository _repo;
        private readonly CheckListSetValidator _validator;

        public CheckListSetService(CheckListSetRepository repo)
        {
            _repo = repo;
            _validator = new CheckListSetValidator();
        }

        public BaseResponse GetAll(bool onlyActive, bool onlyLatest)
        {
            try
            {
                var list = _repo.GetAll(onlyActive, onlyLatest);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load checklist sets.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByIdWithQuestions(int setId)
        {
            try
            {
                var model = _repo.GetByIdWithQuestions(setId);
                if (model == null)
                    return Response.Fail("Checklist Set not found.");

                return Response.Ok(model);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load checklist set.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetQuestionsForSet(int setId)
        {
            try 
            {
                var list = _repo.GetQuestionsForSet(setId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load questions for checklist set.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse HasSubmission(int setId)
        {
            try
            {
                bool has = _repo.HasSubmission(setId);
                return Response.Ok(has);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to verify checklist set linkage.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveWithQuestions(CheckListSetDao model, int currentUserId)
        {
            try
            {
                var val = _validator.Validate(model);
                if (!val.IsValid)
                {
                    var errors = val.Errors.Select(e => e.ErrorMessage).ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                bool isUpdate = model.SetId > 0;
                bool hasSubmission = isUpdate && _repo.HasSubmission(model.SetId);
                bool selectionChanged = false;

                if (isUpdate)
                {
                    var existingSet = _repo.GetByIdWithQuestions(model.SetId);
                    var existingQuestions = existingSet?.Questions ?? Enumerable.Empty<CheckListSetQuestionDao>();
                    selectionChanged = HasQuestionSelectionChanged(existingQuestions, model.Questions);
                }

                bool createNewVersion = model.CreateNewVersion;

                if (isUpdate)
                {
                    if (!selectionChanged)
                    {
                        // No add/remove: always update same version.
                        createNewVersion = false;
                    }
                    else if (hasSubmission)
                    {
                        // Submission exists + selection changed => force new version.
                        createNewVersion = true;
                    }
                }

                int targetSetId;
                if (isUpdate && !createNewVersion)
                {
                    // Update current version (no version bump)
                    _repo.UpdateHeader(model, currentUserId);
                    targetSetId = model.SetId;
                }
                else
                {
                    // Insert new version (new or from existing)
                    int sourceSetId = isUpdate ? model.SetId : 0;
                    targetSetId = _repo.InsertVersion(model, currentUserId, sourceSetId);
                }

                // Save questions for target SetId
                _repo.DeleteQuestionsBySet(targetSetId);

                int sort = 1;
                foreach (var q in model.Questions.OrderBy(x => x.SortOrder))
                {
                    q.SetId = targetSetId;
                    q.SortOrder = sort++;
                    _repo.InsertQuestion(q, currentUserId);
                }

                model.SetId = targetSetId;
                model.CreateNewVersion = createNewVersion;
                string msg = (!isUpdate || createNewVersion)
                    ? "Checklist Set created successfully (new version)."
                    : "Checklist Set updated successfully.";

                return Response.Ok(model, msg);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save checklist set.",
                    new List<string> { ex.Message });
            }
        }

        private static bool HasQuestionSelectionChanged(
            IEnumerable<CheckListSetQuestionDao> existing,
            IEnumerable<CheckListSetQuestionDao> incoming)
        {
            var existingIds = new HashSet<int>(
                (existing ?? Enumerable.Empty<CheckListSetQuestionDao>())
                    .Select(q => q.QuestionId));

            var incomingIds = new HashSet<int>(
                (incoming ?? Enumerable.Empty<CheckListSetQuestionDao>())
                    .Select(q => q.QuestionId));

            return !existingIds.SetEquals(incomingIds);
        }
    }
}
