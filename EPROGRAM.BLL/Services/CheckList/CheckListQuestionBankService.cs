using EPROGRAM.BLL.Interfaces.Checklist;
using EPROGRAM.BLL.Validators.CheckList;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.CheckList;
using EPROGRAM.DAO.Entities.CheckList;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPROGRAM.BLL.Services.CheckList
{
    public class CheckListQuestionBankService : ICheckListQuestionBankService
    {
        private readonly CheckListQuestionBankRepository _qbRepo;
        private readonly CheckListQuestionBankOptionRepository _optRepo;

        private static readonly HashSet<string> OptionBasedTypes =
            new HashSet<string>(new[] { "RadioButton", "CheckBox", "Dropdown" });

        public CheckListQuestionBankService(
            CheckListQuestionBankRepository qbRepo,
            CheckListQuestionBankOptionRepository optRepo)
        {
            _qbRepo = qbRepo;
            _optRepo = optRepo;
        }

        public BaseResponse GetAll(bool onlyActive)
        {
            try
            {
                var list = _qbRepo.GetAll(onlyActive);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load questions.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetWithOptionsById(int questionId)
        {
            try
            {
                var header = _qbRepo.GetById(questionId);
                if (header == null)
                    return Response.Fail("Question not found.");

                header.Options = _optRepo.GetByQuestion(questionId);
                var dep = _qbRepo.GetDependencySummary(questionId);
                header.UsedInSetCount = dep.UsedCount;
                header.UsedSetNames = dep.UsedSetNames ?? string.Empty;
                return Response.Ok(header);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load question.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SoftDelete(int questionId, int currentUserId)
        {
            var db = new DataAccessManager();

            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

                // 1) dependency check in same tx
                var dep = _qbRepo.GetDependencySummary(db, questionId);

                if (dep.UsedCount > 0)
                {
                    db.SqlConnectionClose(true);

                    var errs = new List<string>
                    {
                        $"This question is used in {dep.UsedCount} checklist set(s).",
                        string.IsNullOrWhiteSpace(dep.UsedSetNames)
                            ? "Please remove this question from checklist set first."
                            : ("Used in: " + dep.UsedSetNames)
                    };

                    return Response.Fail("Cannot inactivate this question.", errs);
                }

                // 2) soft delete master
                bool ok = _qbRepo.SoftDelete(db, questionId, currentUserId);
                if (!ok)
                {
                    db.SqlConnectionClose(true);
                    return Response.Fail("Delete failed.");
                }

                // 3) soft delete all options
                _optRepo.SoftDeleteByQuestion(db, questionId, currentUserId);

                db.SqlConnectionClose(false); // COMMIT
                return Response.Ok(true, "Question inactivated successfully.");
            }
            catch (Exception ex)
            {
                db.SqlConnectionClose(true); // ROLLBACK
                return Response.Fail("Failed to delete question.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveWithOptions(CheckListQuestionBankDao model, int currentUserId)
        {
            var db = new DataAccessManager();

            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

                var validator = new CheckListQuestionBankValidator(_qbRepo);
                var vr = validator.Validate(model);

                if (!vr.IsValid)
                {
                    db.SqlConnectionClose(true);
                    var errors = vr.Errors.Select(e => e.ErrorMessage).Distinct().ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                bool isNew = model.QuestionId == 0;

                if (!isNew && !model.IsActive)
                {
                    var dep = _qbRepo.GetDependencySummary(db, model.QuestionId);
                    if (dep.UsedCount > 0)
                    {
                        db.SqlConnectionClose(true);
                        var errors = new List<string>
                        {
                            "Cannot inactivate this question while checklist set(s) are linked.",
                            string.IsNullOrWhiteSpace(dep.UsedSetNames) ? string.Empty : ("Used in: " + dep.UsedSetNames)
                        }.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
                        return Response.Fail("Validation failed.", errors);
                    }
                }

                // 1) MASTER
                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.QuestionId = _qbRepo.Insert(db, model);

                    if (model.QuestionId <= 0)
                    {
                        db.SqlConnectionClose(true);
                        return Response.Fail("Insert failed.");
                    }
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _qbRepo.Update(db, model);
                    if (!ok)
                    {
                        db.SqlConnectionClose(true);
                        return Response.Fail("Update failed.");
                    }
                }

                // 2) DETAIL (OPTIONS)
                bool optionBased = IsOptionBased(model.AnswerGroupType);

                if (!optionBased)
                {
                    _optRepo.SoftDeleteByQuestion(db, model.QuestionId, currentUserId);
                }
                else
                {
                    var optionTexts = (model.Options ?? new List<CheckListQuestionBankOptionDao>())
                        .Where(o => !string.IsNullOrWhiteSpace(o.OptionText))
                        .Select(o =>
                        {
                            o.OptionText = o.OptionText.Trim();
                            return o;
                        })
                        .ToList();

                    _optRepo.UpsertOptions(db, model.QuestionId, optionTexts, currentUserId);
                }

                db.SqlConnectionClose(false); // ✅ COMMIT master+detail together

                string msg = isNew ? "Question created successfully." : "Question updated successfully.";
                return Response.Ok(model, msg);
            }
            catch (Exception ex)
            {
                db.SqlConnectionClose(true); // ✅ rollback master+detail
                return Response.Fail("Failed to save question.", new List<string> { ex.Message });
            }
        }

        private static bool IsOptionBased(string? type)
        {
            if (string.IsNullOrWhiteSpace(type)) return false;
            return OptionBasedTypes.Contains(type.Trim());
        }
    }
}
