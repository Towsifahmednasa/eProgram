using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Training;
using ProductDDLDao = EPROGRAM.DAO.Entities.StockIn.ProductDDLDao;
using EPROGRAM.DAO.Entities.Auth;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.Json;
using System.Linq;

namespace EPROGRAM.DAL.Repositories.Training
{
    public class TrainingInfoRepository
    {
        // ============ SAVE (Master + 3 Details) ============
        public int SaveWithDetails(TrainingInfoMasterDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool isNew = model.TrainingInfoMasterId == 0;

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.TrainingInfoMasterId = InsertMaster(model, db);

                    if (model.TrainingInfoMasterId <= 0)
                        throw new InvalidOperationException("Insert failed.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = UpdateMaster(model, db);
                    if (!ok)
                        throw new InvalidOperationException("Update failed.");
                }

                DeleteTrainers(model.TrainingInfoMasterId, db);
                DeleteCosts(model.TrainingInfoMasterId, db);
                DeleteMaterials(model.TrainingInfoMasterId, db);

                foreach (var t in (model.Trainers ?? new List<TrainerInfoDao>())
                    .Where(x => !string.IsNullOrWhiteSpace(x.TrainerName)))
                {
                    InsertTrainer(model.TrainingInfoMasterId, t.TrainerName!, t.TrainerType, db);
                }

                foreach (var c in (model.Costs ?? new List<TrainingCostInfoDao>())
                    .Where(x => x.ParticularId > 0 || x.TrainingCost > 0 || !string.IsNullOrWhiteSpace(x.CostDescription) || !string.IsNullOrWhiteSpace(x.CostAttachment)))
                {
                    InsertCost(model.TrainingInfoMasterId, c.ParticularId, c.TrainingCost, c.CostAttachment, c.CostDescription, db);
                }

                foreach (var m in (model.Materials ?? new List<TrainingMaterialInfoDao>())
                    .Where(x => x.ProductId > 0 && x.MaterialQuantity > 0))
                {
                    InsertMaterial(model.TrainingInfoMasterId, m.UOMId, m.ProductId, m.MaterialQuantity, db);
                }

                if (isNew)
                {
                    if (model.Participants != null && model.Participants.Count > 0)
                    {
                        var participants = model.Participants
                            .Where(p => p.ProviderId > 0)
                            .Select(p => new
                            {
                                providerId = p.ProviderId,
                                status = string.IsNullOrWhiteSpace(p.Status) ? "Selected" : p.Status
                            })
                            .ToList();

                        if (participants.Count > 0)
                        {
                            string participantsJson = JsonSerializer.Serialize(participants);
                            var approvals = (model.ApprovalFlows ?? new List<TrainingParticipantApprovalDao>())
                                .Where(a => a.Step > 0 && a.UserId > 0)
                                .Select(a => new { step = a.Step, userId = a.UserId })
                                .ToList();

                            string? approvalsJson = approvals.Count > 0 ? JsonSerializer.Serialize(approvals) : null;
                            InsertParticipants(model.TrainingInfoMasterId, currentUserId, participantsJson, approvalsJson, db);
                        }
                    }
                }
                else
                {
                    // sync participants + approvals (no hard delete)
                    var participants = (model.Participants ?? new List<TrainingParticipantDao>())
                        .Where(p => p.ProviderId > 0)
                        .Select(p => new {
                            providerId = p.ProviderId,
                            status = string.IsNullOrWhiteSpace(p.Status) ? "Selected" : p.Status
                        }).ToList();

                    var approvals = (model.ApprovalFlows ?? new List<TrainingParticipantApprovalDao>())
                        .Where(a => a.Step > 0 && a.UserId > 0)
                        .Select(a => new { step = a.Step, userId = a.UserId })
                        .ToList();

                    string participantsJson = JsonSerializer.Serialize(participants);
                    string approvalsJson = approvals.Count > 0 ? JsonSerializer.Serialize(approvals) : null;

                    // NEW SP (sync/upsert)
                    SyncParticipantsAndApprovals(model.TrainingInfoMasterId, currentUserId, participantsJson, approvalsJson, db);
                }

                // Save proposed PO/FO assignments to tbl_Provider_UserAssign_Approval
                try
                {
                    SaveProposedAssignmentsFromTraining(model.TrainingInfoMasterId, model.ProgramId, model.Participants, currentUserId, db);
                }
                catch
                {
                    // Non-blocking staging save if table not yet migrated
                }

                db.SqlConnectionClose();
                return model.TrainingInfoMasterId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void SaveProposedAssignmentsFromTraining(int trainingInfoMasterId, int programId, IEnumerable<TrainingParticipantDao>? participants, int userId, DataAccessManager db)
        {
            if (participants == null) return;
            var list = participants
                .Where(p => p.ProviderId > 0 && p.ProposedPoFoUserId.HasValue && p.ProposedPoFoUserId.Value > 0)
                .Select(p => new
                {
                    ProviderId = p.ProviderId,
                    ProposedUserId = p.ProposedPoFoUserId!.Value
                })
                .ToList();

            if (list.Count == 0) return;

            string json = JsonSerializer.Serialize(list);
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId),
                new SqlParameter("@ProgramId", programId),
                new SqlParameter("@EntryBy", userId),
                new SqlParameter("@AssignmentsJson", json)
            };

            db.UpdateData("sp_Provider_UserAssign_Approval_SaveFromTraining", param);
        }
        public void SyncParticipantsAndApprovals(int trainingInfoMasterId, int userId, string participantsJson, string approvalsJson, DataAccessManager db)
        {
            var param = new List<SqlParameter>
    {
        new SqlParameter("@UserId", userId),
        new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId),
        new SqlParameter("@ParticipantsJson", participantsJson),
        new SqlParameter("@ApprovalsJson", (object?)approvalsJson ?? DBNull.Value)
    };

            db.UpdateData("sp_Training_SyncParticipantsAndApprovals", param);
        }

        // ============ CRUD ============
        public List<TrainingInfoMasterDao> GetAll(int? loginUserId = null)
        {
            var list = new List<TrainingInfoMasterDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };
                DataTable? dt = db.GetDataTable("sp_TrainingInfo_GetAll", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingInfoMasterDao
                    {
                        TrainingInfoMasterId = r.Field<int>("TrainingInfoMasterId"),
                        TrainingName = r.Table.Columns.Contains("TrainingName") ? r.Field<string?>("TrainingName") : null,
                        VenuAndAddress = r.Table.Columns.Contains("VenuAndAddress") ? r.Field<string?>("VenuAndAddress") : null,
                        ProgramId = r.Table.Columns.Contains("ProgramId") ? r.Field<int?>("ProgramId") ?? 0 : 0,
                        ProgramName = r.Table.Columns.Contains("ProgramName") ? (r.Field<string>("ProgramName") ?? "") : "",
                        FromDate = r.Table.Columns.Contains("FromDate") ? r.Field<DateTime?>("FromDate") : null,
                        ToDate = r.Table.Columns.Contains("ToDate") ? r.Field<DateTime?>("ToDate") : null,
                        TrainingTeamMasterId = r.Table.Columns.Contains("TrainingTeamMasterId") ? r.Field<int?>("TrainingTeamMasterId") ?? 0 : 0,
                        TrainingTeamName = r.Table.Columns.Contains("TrainingTeamName") ? (r.Field<string>("TrainingTeamName") ?? "") : "",
                        TrainingType = r.Table.Columns.Contains("TrainingType") ? r.Field<string?>("TrainingType") : null,
                        Remarks = r.Table.Columns.Contains("Remarks") ? r.Field<string?>("Remarks") : null,
                        TotalTrainigAttendedPerson = r.Table.Columns.Contains("TotalTrainigAttendedPerson") ? r.Field<int?>("TotalTrainigAttendedPerson") : null,
                        Attachment = r.Table.Columns.Contains("Attachment") ? r.Field<string?>("Attachment") : null,
                        FirstApprover = r.Table.Columns.Contains("FirstApprover") ? r.Field<string?>("FirstApprover") : null,
                        FirstApproveDate = r.Table.Columns.Contains("FirstApproveDate") ? r.Field<DateTime?>("FirstApproveDate") : null,
                        SecondApprover = r.Table.Columns.Contains("SecondApprover") ? r.Field<string?>("SecondApprover") : null,
                        ApproveDate = r.Table.Columns.Contains("ApproveDate") ? r.Field<DateTime?>("ApproveDate") : (r.Table.Columns.Contains("SecondApproveDate") ? r.Field<DateTime?>("SecondApproveDate") : null),
                        ApprovalStatus = r.Table.Columns.Contains("ApprovalStatus") ? r.Field<string?>("ApprovalStatus") : null,
                        ReturnRemarks = r.Table.Columns.Contains("ReturnRemarks") ? r.Field<string?>("ReturnRemarks") : null
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int GetMasterIdByRequestId(int trainingParticipantRequestId)
        {
            if (trainingParticipantRequestId <= 0) return 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@RequestId", trainingParticipantRequestId) };
                string query = "SELECT TOP 1 TrainingInfoMasterId FROM tbl_TrainingParticipant_Request WHERE TrainingParticipantRequestId = @RequestId";
                DataTable? dt = db.GetDataTableByQuery(query, param);
                db.SqlConnectionClose();

                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["TrainingInfoMasterId"] != DBNull.Value)
                {
                    return Convert.ToInt32(dt.Rows[0]["TrainingInfoMasterId"]);
                }
                return 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return 0;
            }
        }

        public TrainingInfoMasterDao? GetById(int trainingInfoMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId) };
                DataTable? dt = db.GetDataTable("sp_TrainingInfo_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                {
                    int masterId = GetMasterIdByRequestId(trainingInfoMasterId);
                    if (masterId > 0 && masterId != trainingInfoMasterId)
                    {
                        return GetById(masterId);
                    }
                    return null;
                }

                var r = dt.Rows[0];
                return new TrainingInfoMasterDao
                {
                    TrainingInfoMasterId = r.Field<int>("TrainingInfoMasterId"),
                    TrainingName = r.Table.Columns.Contains("TrainingName") ? r.Field<string?>("TrainingName") : null,
                    VenuAndAddress = r.Table.Columns.Contains("VenuAndAddress") ? r.Field<string?>("VenuAndAddress") : null,
                    ProgramId = r.Table.Columns.Contains("ProgramId") ? r.Field<int?>("ProgramId") ?? 0 : 0,
                    ProgramName = r.Table.Columns.Contains("ProgramName") ? (r.Field<string>("ProgramName") ?? "") : "",
                    FromDate = r.Table.Columns.Contains("FromDate") ? r.Field<DateTime?>("FromDate") : null,
                    ToDate = r.Table.Columns.Contains("ToDate") ? r.Field<DateTime?>("ToDate") : null,
                    TrainingTeamMasterId = r.Table.Columns.Contains("TrainingTeamMasterId") ? r.Field<int?>("TrainingTeamMasterId") ?? 0 : 0,
                    TrainingTeamName = r.Table.Columns.Contains("TrainingTeamName") ? (r.Field<string>("TrainingTeamName") ?? "") : "",
                    TrainingType = r.Table.Columns.Contains("TrainingType") ? r.Field<string?>("TrainingType") : null,
                    Remarks = r.Table.Columns.Contains("Remarks") ? r.Field<string?>("Remarks") : null,
                    TotalTrainigAttendedPerson = r.Table.Columns.Contains("TotalTrainigAttendedPerson") ? r.Field<int?>("TotalTrainigAttendedPerson") : null,
                    Attachment = r.Table.Columns.Contains("Attachment") ? r.Field<string?>("Attachment") : null,
                    ApprovalStatus = r.Table.Columns.Contains("ApprovalStatus") ? r.Field<string?>("ApprovalStatus") : "Pending"
                };
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainerInfoDao> GetTrainers(int trainingInfoMasterId)
        {
            var list = new List<TrainerInfoDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId) };
                DataTable? dt = db.GetDataTable("sp_TrainingInfo_GetTrainersByMaster", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainerInfoDao
                    {
                        TrainerInfoId = r.Table.Columns.Contains("TrainerInfoId") ? r.Field<int?>("TrainerInfoId") ?? 0 : 0,
                        TrainingInfoMasterId = r.Table.Columns.Contains("TrainingInfoMasterId") ? r.Field<int?>("TrainingInfoMasterId") ?? trainingInfoMasterId : trainingInfoMasterId,
                        TrainerName = r.Table.Columns.Contains("TrainerName") ? r.Field<string?>("TrainerName") : null,
                        TrainerType = r.Table.Columns.Contains("TrainerType") ? r.Field<string?>("TrainerType") : null
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainingCostInfoDao> GetCosts(int trainingInfoMasterId)
        {
            var list = new List<TrainingCostInfoDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId) };
                DataTable? dt = db.GetDataTable("sp_TrainingInfo_GetCostsByMaster", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingCostInfoDao
                    {
                        TrainigCostInfoId = r.Table.Columns.Contains("TrainigCostInfoId") ? r.Field<int?>("TrainigCostInfoId") ?? 0 : 0,
                        TrainingInfoMasterId = r.Table.Columns.Contains("TrainingInfoMasterId") ? r.Field<int?>("TrainingInfoMasterId") ?? trainingInfoMasterId : trainingInfoMasterId,
                        ParticularId = r.Table.Columns.Contains("ParticularId") ? r.Field<int?>("ParticularId") ?? 0 : 0,
                        ParticularName = r.Table.Columns.Contains("ParticularName") ? (r.Field<string>("ParticularName") ?? "") : "",
                        TrainingCost = r.Table.Columns.Contains("TrainingCost") ? Convert.ToDecimal(r["TrainingCost"]) : 0,
                        CostAttachment = r.Table.Columns.Contains("CostAttachment") ? r.Field<string?>("CostAttachment") : null,
                        CostDescription = r.Table.Columns.Contains("CostDescription") ? r.Field<string?>("CostDescription") : null
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainingMaterialInfoDao> GetMaterials(int trainingInfoMasterId)
        {
            var list = new List<TrainingMaterialInfoDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId) };
                DataTable? dt = db.GetDataTable("sp_TrainingInfo_GetMaterialsByMaster", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingMaterialInfoDao
                    {
                        TrainingMaterialInfoId = r.Table.Columns.Contains("TrainingMaterialInfoId") ? r.Field<int?>("TrainingMaterialInfoId") ?? 0 : 0,
                        TrainingInfoMasterId = r.Table.Columns.Contains("TrainingInfoMasterId") ? r.Field<int?>("TrainingInfoMasterId") ?? trainingInfoMasterId : trainingInfoMasterId,
                        ProductId = r.Table.Columns.Contains("ProductId") ? r.Field<int?>("ProductId") ?? 0 : 0,
                        ProductName = r.Table.Columns.Contains("ProductName") ? (r.Field<string>("ProductName") ?? "") : "",
                        UOMId = r.Table.Columns.Contains("UOMId") ? r.Field<int?>("UOMId") : null,
                        UOM = r.Table.Columns.Contains("UOM") ? (r.Field<string>("UOM") ?? "") : "",
                        MaterialQuantity = r.Table.Columns.Contains("MaterialQuantity") ? Convert.ToDecimal(r["MaterialQuantity"]) : 0
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainingParticipantDao> GetParticipants(int trainingInfoMasterId)
        {
            var list = new List<TrainingParticipantDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId) };
                DataTable? dt = db.GetDataTable("sp_Get_TrainingParticipantDetailBy_TrainingMasterID", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingParticipantDao
                    {
                        TrainingParticipantDetailId = r.Table.Columns.Contains("TrainingParticipantDetailId")
                            ? r.Field<int?>("TrainingParticipantDetailId") ?? 0
                            : (r.Table.Columns.Contains("TrainingParticipantDetailID") ? r.Field<int?>("TrainingParticipantDetailID") ?? 0 : 0),
                        TrainingParticipantRequestId = r.Table.Columns.Contains("TrainingParticipantRequestId")
                            ? r.Field<int?>("TrainingParticipantRequestId") ?? 0
                            : (r.Table.Columns.Contains("TrainingParticipantRequestID") ? r.Field<int?>("TrainingParticipantRequestID") ?? 0 : 0),
                        ProviderId = r.Table.Columns.Contains("ProviderId")
                            ? r.Field<int?>("ProviderId") ?? 0
                            : r.Table.Columns.Contains("ProviderID")
                                ? r.Field<int?>("ProviderID") ?? 0
                                : r.Table.Columns.Contains("ProviderMasterId")
                                    ? r.Field<int?>("ProviderMasterId") ?? 0
                                    : r.Table.Columns.Contains("ProviderMasterID")
                                        ? r.Field<int?>("ProviderMasterID") ?? 0
                                        : 0,
                        ProviderName = r.Table.Columns.Contains("ProviderName") ? (r.Field<string>("ProviderName") ?? "") : "",
                        ProgramName = r.Table.Columns.Contains("ProgramName") ? (r.Field<string>("ProgramName") ?? "") : "",
                        MobileNo = r.Table.Columns.Contains("MobileNo") ? (r.Field<string>("MobileNo") ?? "") : "",
                        UnionName = r.Table.Columns.Contains("UnionName") ? (r.Field<string>("UnionName") ?? "") : "",
                        PresentAddress = r.Table.Columns.Contains("PresentAddress") ? (r.Field<string>("PresentAddress") ?? "") : "",
                        ThanaName = r.Table.Columns.Contains("ThanaName") ? (r.Field<string>("ThanaName") ?? "") : "",
                        DistrictName = r.Table.Columns.Contains("DistrictName") ? (r.Field<string>("DistrictName") ?? "") : "",
                        DivisionName = r.Table.Columns.Contains("DivisionName") ? (r.Field<string>("DivisionName") ?? "") : "",
                        EnrolledPerson = r.Table.Columns.Contains("EnrolledPerson") ? (r.Field<string>("EnrolledPerson") ?? "") : "",
                        EnrolledPersonUserId = r.Table.Columns.Contains("EnrolledPersonUserId") ? (r.IsNull("EnrolledPersonUserId") ? null : Convert.ToInt32(r["EnrolledPersonUserId"])) : null,
                        Status = r.Table.Columns.Contains("Status") ? (r.Field<string>("Status") ?? "") : null,
                        ProposedPoFoUserId = r.Table.Columns.Contains("ProposedPoFoUserId")
                            ? (r.IsNull("ProposedPoFoUserId") ? null : Convert.ToInt32(r["ProposedPoFoUserId"]))
                            : (r.Table.Columns.Contains("PoFoUserId") && !r.IsNull("PoFoUserId") ? Convert.ToInt32(r["PoFoUserId"]) : null),
                        ProposedPoFoUserName = r.Table.Columns.Contains("ProposedPoFoUserName")
                            ? (r.Field<string?>("ProposedPoFoUserName") ?? "")
                            : (r.Table.Columns.Contains("PoFoUserName") ? (r.Field<string?>("PoFoUserName") ?? "") : "")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainingParticipantApprovalDao> GetApprovalFlows(int trainingInfoMasterId)
        {
            var list = new List<TrainingParticipantApprovalDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId) };
                DataTable? dt = db.GetDataTable("sp_Get_TrainingParticipantApprovalBy_TrainingMasterID", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingParticipantApprovalDao
                    {
                        TrainingParticipantApprovalId = r.Table.Columns.Contains("TrainingParticipantApprovalId")
                            ? (r.Field<int?>("TrainingParticipantApprovalId") ?? 0)
                            : (r.Table.Columns.Contains("TrainingParticipantApprovalID") ? r.Field<int?>("TrainingParticipantApprovalID") ?? 0 : 0),
                        TrainingParticipantRequestId = r.Table.Columns.Contains("TrainingParticipantRequestId")
                            ? (r.Field<int?>("TrainingParticipantRequestId") ?? 0)
                            : (r.Table.Columns.Contains("TrainingParticipantRequestID") ? r.Field<int?>("TrainingParticipantRequestID") ?? 0 : 0),
                        Step = r.Table.Columns.Contains("ApprovalStep")
                            ? (r.Field<int?>("ApprovalStep") ?? 0)
                            : (r.Table.Columns.Contains("Step") ? r.Field<int?>("Step") ?? 0 : 0),
                        UserId = r.Table.Columns.Contains("ApproverUserId")
                            ? (r.Field<int?>("ApproverUserId") ?? 0)
                            : (r.Table.Columns.Contains("UserId") ? r.Field<int?>("UserId") ?? 0 : 0),
                        UserName = r.Table.Columns.Contains("UserName")
                            ? (r.Field<string>("UserName") ?? "")
                            : (r.Table.Columns.Contains("ApproverName") ? (r.Field<string>("ApproverName") ?? "") : ""),
                        Status = r.Table.Columns.Contains("Status") ? (r.Field<string>("Status") ?? "") : null,
                        ActionByUserId = r.Table.Columns.Contains("ActionByUserId")
                            ? r.Field<int?>("ActionByUserId")
                            : (r.Table.Columns.Contains("ActionByUserID") ? r.Field<int?>("ActionByUserID") : null),
                        ActionAt = r.Table.Columns.Contains("ActionAt") ? r.Field<DateTime?>("ActionAt") : null
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainingParticipantDao> GetProviderTrainingList(string? trainingType)
        {
            var list = new List<TrainingParticipantDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingType", (object?)trainingType ?? DBNull.Value)
                };
                DataTable? dt = db.GetDataTable("sp_Provider_Training_GetList", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingParticipantDao
                    {
                        ProviderId = r.Table.Columns.Contains("ProviderId") ? r.Field<int?>("ProviderId") ?? 0 : 0,
                        ProviderCode = r.Table.Columns.Contains("ProviderCode") ? (r.Field<string>("ProviderCode") ?? "") : "",
                        ProviderName = r.Table.Columns.Contains("ProviderName") ? (r.Field<string>("ProviderName") ?? "") : "",
                        ProgramName = r.Table.Columns.Contains("ProgramName") ? (r.Field<string>("ProgramName") ?? "") : "",
                        ApprovalStatus = r.Table.Columns.Contains("ApprovalStatus") ? (r.Field<string>("ApprovalStatus") ?? "") : "",
                        MobileNo = r.Table.Columns.Contains("MobileNo") ? (r.Field<string>("MobileNo") ?? "") : "",
                        UnionName = r.Table.Columns.Contains("UnionName") ? (r.Field<string>("UnionName") ?? "") : "",
                        ThanaName = r.Table.Columns.Contains("ThanaName") ? (r.Field<string>("ThanaName") ?? "") : "",
                        DistrictName = r.Table.Columns.Contains("DistrictName") ? (r.Field<string>("DistrictName") ?? "") : "",
                        DivisionName = r.Table.Columns.Contains("DivisionName") ? (r.Field<string>("DivisionName") ?? "") : "",
                        EnrolledPerson = r.Table.Columns.Contains("EnrolledPerson") ? (r.Field<string>("EnrolledPerson") ?? "") : "",
                        EnrolledPersonUserId = r.Table.Columns.Contains("EnrolledPersonUserId") ? (r.IsNull("EnrolledPersonUserId") ? null : Convert.ToInt32(r["EnrolledPersonUserId"])) : null
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainingParticipantAttendanceDao> GetAttendance(int trainingInfoMasterId)
        {
            var list = new List<TrainingParticipantAttendanceDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId) };
                DataTable? dt = db.GetDataTable("sp_Get_TrainingParticipantAttendaceBy_TrainingMasterID", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingParticipantAttendanceDao
                    {
                        AttendanceDate = r.Table.Columns.Contains("AttendanceDate") ? r.Field<DateTime?>("AttendanceDate") : null,
                        ProviderId = r.Table.Columns.Contains("ProviderId") ? r.Field<int?>("ProviderId") ?? 0 : 0,
                        ProviderName = r.Table.Columns.Contains("ProviderName") ? (r.Field<string>("ProviderName") ?? "") : "",
                        MobileNo = r.Table.Columns.Contains("MobileNo") ? (r.Field<string>("MobileNo") ?? "") : "",
                        PresentAddress = r.Table.Columns.Contains("PresentAddress") ? (r.Field<string>("PresentAddress") ?? "") : "",
                        ThanaName = r.Table.Columns.Contains("ThanaName") ? (r.Field<string>("ThanaName") ?? "") : "",
                        DistrictName = r.Table.Columns.Contains("DistrictName") ? (r.Field<string>("DistrictName") ?? "") : "",
                        DivisionName = r.Table.Columns.Contains("DivisionName") ? (r.Field<string>("DivisionName") ?? "") : "",
                        EnrolledPerson = r.Table.Columns.Contains("EnrolledPerson") ? (r.Field<string>("EnrolledPerson") ?? "") : ""
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool CancelTraining(int trainingInfoMasterId, int currentUserId, string? remarks)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId),
                    new SqlParameter("@UserId", currentUserId),
                    new SqlParameter("@Remarks", string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks.Trim())
                };
                bool ok = db.UpdateData("sp_Training_Cancel", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Delete(int trainingInfoMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId) };
                bool ok = db.UpdateData("sp_TrainingInfo_Delete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ============ MASTER OPS ============
        public int InsertMaster(TrainingInfoMasterDao m)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = InsertMaster(m, db);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int InsertMaster(TrainingInfoMasterDao m, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingName", (object?)m.TrainingName ?? DBNull.Value),
                new SqlParameter("@VenuAndAddress", (object?)m.VenuAndAddress ?? DBNull.Value),
                new SqlParameter("@ProgramId", (object?)m.ProgramId ?? DBNull.Value),
                new SqlParameter("@FromDate", (object?)m.FromDate ?? DBNull.Value),
                new SqlParameter("@ToDate", (object?)m.ToDate ?? DBNull.Value),
                new SqlParameter("@TrainingTeamMasterId", (object?)m.TrainingTeamMasterId ?? DBNull.Value),
                new SqlParameter("@TrainingType", (object?)m.TrainingType ?? DBNull.Value),
                new SqlParameter("@Remarks", (object?)m.Remarks ?? DBNull.Value),
                new SqlParameter("@TotalTrainigAttendedPerson", (object?)m.TotalTrainigAttendedPerson ?? DBNull.Value),
                new SqlParameter("@Attachment", (object?)m.Attachment ?? DBNull.Value),
                new SqlParameter("@EntryBy", (object?)m.EntryBy ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_TrainingInfo_InsertMaster", param);
        }

        public bool UpdateMaster(TrainingInfoMasterDao m)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = UpdateMaster(m, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool UpdateMaster(TrainingInfoMasterDao m, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingInfoMasterId", m.TrainingInfoMasterId),
                new SqlParameter("@TrainingName", (object?)m.TrainingName ?? DBNull.Value),
                new SqlParameter("@VenuAndAddress", (object?)m.VenuAndAddress ?? DBNull.Value),
                new SqlParameter("@ProgramId", (object?)m.ProgramId ?? DBNull.Value),
                new SqlParameter("@FromDate", (object?)m.FromDate ?? DBNull.Value),
                new SqlParameter("@ToDate", (object?)m.ToDate ?? DBNull.Value),
                new SqlParameter("@TrainingTeamMasterId", (object?)m.TrainingTeamMasterId ?? DBNull.Value),
                new SqlParameter("@TrainingType", (object?)m.TrainingType ?? DBNull.Value),
                new SqlParameter("@Remarks", (object?)m.Remarks ?? DBNull.Value),
                new SqlParameter("@TotalTrainigAttendedPerson", (object?)m.TotalTrainigAttendedPerson ?? DBNull.Value),
                new SqlParameter("@Attachment", (object?)m.Attachment ?? DBNull.Value),
                new SqlParameter("@UpdateBy", (object?)m.UpdateBy ?? DBNull.Value)
            };

            return db.UpdateData("sp_TrainingInfo_UpdateMaster", param);
        }

        // ============ DETAIL OPS ============
        public bool DeleteTrainers(int trainingInfoMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = DeleteTrainers(trainingInfoMasterId, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool DeleteTrainers(int trainingInfoMasterId, DataAccessManager db)
        {
            var param = new List<SqlParameter> { new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId) };
            return db.UpdateData("sp_TrainingInfo_DeleteTrainersByMaster", param);
        }

        public bool DeleteCosts(int trainingInfoMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = DeleteCosts(trainingInfoMasterId, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool DeleteCosts(int trainingInfoMasterId, DataAccessManager db)
        {
            var param = new List<SqlParameter> { new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId) };
            return db.UpdateData("sp_TrainingInfo_DeleteCostsByMaster", param);
        }

        public bool DeleteMaterials(int trainingInfoMasterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = DeleteMaterials(trainingInfoMasterId, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool DeleteMaterials(int trainingInfoMasterId, DataAccessManager db)
        {
            var param = new List<SqlParameter> { new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId) };
            return db.UpdateData("sp_TrainingInfo_DeleteMaterialsByMaster", param);
        }

        public int InsertTrainer(int trainingInfoMasterId, string trainerName, string? trainerType)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = InsertTrainer(trainingInfoMasterId, trainerName, trainerType, db);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int InsertTrainer(int trainingInfoMasterId, string trainerName, string? trainerType, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId),
                new SqlParameter("@TrainerName", (object?)trainerName ?? DBNull.Value),
                new SqlParameter("@TrainerType", (object?)trainerType ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_TrainingInfo_InsertTrainer", param);
        }

        public int InsertCost(int trainingInfoMasterId, int particularId, decimal trainingCost, string? costAttachment, string? costDescription)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = InsertCost(trainingInfoMasterId, particularId, trainingCost, costAttachment, costDescription, db);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int InsertCost(int trainingInfoMasterId, int particularId, decimal trainingCost, string? costAttachment, string? costDescription, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId),
                new SqlParameter("@ParticularId", (object?)particularId ?? DBNull.Value),
                new SqlParameter("@TrainingCost", (object?)trainingCost ?? DBNull.Value),
                new SqlParameter("@CostAttachment", (object?)costAttachment ?? DBNull.Value),
                new SqlParameter("@CostDescription", (object?)costDescription ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_TrainingInfo_InsertCost", param);
        }

        public int InsertParticipants(int trainingInfoMasterId, int userId, string participantsJson, string? approvalsJson, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@UserId", userId),
                new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId),
                new SqlParameter("@ParticipantsJson", (object?)participantsJson ?? DBNull.Value),
                new SqlParameter("@ApprovalsJson", (object?)approvalsJson ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_Training_InsertParticipants", param);
        }
        public int InsertMaterial(int trainingInfoMasterId, int? uomId, int productId, decimal qty)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = InsertMaterial(trainingInfoMasterId, uomId, productId, qty, db);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int InsertMaterial(int trainingInfoMasterId, int? uomId, int productId, decimal qty, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@TrainingInfoMasterId", trainingInfoMasterId),
                new SqlParameter("@UOMId", (object?)uomId ?? DBNull.Value),
                new SqlParameter("@ProductId", (object?)productId ?? DBNull.Value),
                new SqlParameter("@MaterialQuantity", (object?)qty ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_TrainingInfo_InsertMaterial", param);
        }

        // ============ DDL ============
        public List<TrainingProgramDDLDao> GetProgramDDL()
        {
            var list = new List<TrainingProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_PM_Program_Training_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingProgramDDLDao
                    {
                        ProgramId = r.Table.Columns.Contains("ProgramId") ? r.Field<int>("ProgramId") : 0,
                        ProgramName = r.Table.Columns.Contains("ProgramName") ? (r.Field<string>("ProgramName") ?? "") : ""
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainingTeamDDLDao> GetTrainingTeamDDL()
        {
            var list = new List<TrainingTeamDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_TrainingTeamMaster_GetAll");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingTeamDDLDao
                    {
                        TrainingTeamMasterId = r.Field<int>("TrainingTeamMasterId"),
                        TrainingName = r.Table.Columns.Contains("TrainingName") ? (r.Field<string>("TrainingName") ?? "") : (r.Field<string>("TrainingTeamName") ?? "")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainingCostParticularDDLDao> GetCostParticularDDL()
        {
            var list = new List<TrainingCostParticularDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_TrainingCostParticular_Get_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingCostParticularDDLDao
                    {
                        ParticularId = r.Table.Columns.Contains("TrainingParticularId")
                            ? r.Field<int>("TrainingParticularId")
                            : r.Field<int>("ParticularId"),
                        ParticularName = r.Table.Columns.Contains("TrainingParticularName")
                            ? (r.Field<string>("TrainingParticularName") ?? "")
                            : (r.Field<string>("ParticularName") ?? "")
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ProductDDLDao> GetProductDDL()
        {
            var list = new List<ProductDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Product_GetAllForDDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ProductDDLDao
                    {
                        ProductId = r.Field<int>("ProductId"),
                        ProductName = r.Field<string>("ProductName") ?? "",
                        UOMId = r.Table.Columns.Contains("UOMId") ? r.Field<int?>("UOMId") : null,
                        UOM = r.Table.Columns.Contains("UOM") ? (r.Field<string>("UOM") ?? "") : ""
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<AuthUserDao> GetTrainingEntryProgramWiseUserDropdown()
        {
            var list = new List<AuthUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GetTrainingEntryProgramWiseUserDropdown");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new AuthUserDao
                    {
                        UserId = r.Table.Columns.Contains("UserId") ? Convert.ToInt32(r["UserId"]) : 0,
                        UserName = r.Table.Columns.Contains("UserDisplayName") ? (Convert.ToString(r["UserDisplayName"]) ?? "") : ""
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainingPoFoUserDDLDao> GetPoFoUserDDL(int? programId)
        {
            var list = new List<TrainingPoFoUserDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_PO_FO_USER_DDL_TrainingEntry", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new TrainingPoFoUserDDLDao
                    {
                        UserId = r.Table.Columns.Contains("UserId") ? Convert.ToInt32(r["UserId"]) : 0,
                        UserName = r.Table.Columns.Contains("UserName") ? (Convert.ToString(r["UserName"]) ?? "") : ""
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }
    }
}
