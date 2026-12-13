using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Interfaces.ApprovalManagement;
using EPROGRAM.DAO.Entities.ApprovalManagement;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace EPROGRAM.DAL.Repositories.ApprovalManagement
{
    public class TrainingApprovalRepository : ITrainingApprovalRepository
    {
        private const string QueueSpName = "sp_GET_TrainingParticipantApprovalQueue";
        private const string DetailsSpName = "sp_GET_TrainingParticipantApprovalDetails";
        private const string ApprovalActionSpName = "sp_POST_Web_TrainingParticipant_ApprovalAction";
        private readonly string _dbName = DataBase.CSTL_ERP_DB;

        public TrainingApprovalQueuePageDao GetApprovalQueue(int userId)
        {
            var result = new TrainingApprovalQueuePageDao();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(_dbName);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId)
                };

                DataSet? ds = db.GetDataSet(QueueSpName, param);
                db.SqlConnectionClose();

                if (ds == null || ds.Tables.Count == 0)
                {
                    return result;
                }

                var rows = new List<TrainingApprovalQueueRowDao>();
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    rows.Add(MapQueueRow(row));
                }

                if (ds.Tables.Count > 1)
                {
                    var details = new List<TrainingApprovalParticipantRowDao>();
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {
                        details.Add(MapParticipantRow(row));
                    }

                    var detailLookup = details
                        .GroupBy(x => x.TrainingParticipantRequestId)
                        .ToDictionary(g => g.Key, g => g.OrderBy(x => x.ProviderName).ToList());

                    foreach (var item in rows)
                    {
                        if (detailLookup.TryGetValue(item.TrainingParticipantRequestId, out var participants))
                        {
                            item.Participants = participants;
                        }
                    }
                }

                result.Rows = rows.OrderByDescending(x => x.CreatedAt).ToList();
                return result;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TrainingApprovalParticipantRowDao> GetApprovalParticipants(int trainingParticipantRequestId)
        {
            var list = new List<TrainingApprovalParticipantRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(_dbName);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingParticipantRequestId", trainingParticipantRequestId)
                };

                DataTable? dt = db.GetDataTable(DetailsSpName, param);
                db.SqlConnectionClose();

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        list.Add(MapParticipantRow(row));
                    }
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool ProcessApprovalAction(int trainingParticipantRequestId, int userId, string action, string? remarks)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(_dbName);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TrainingParticipantRequestId", trainingParticipantRequestId),
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@Action", action),
                    new SqlParameter("@Remarks", string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks.Trim())
                };

                bool ok = db.UpdateData(ApprovalActionSpName, param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static TrainingApprovalQueueRowDao MapQueueRow(DataRow row)
        {
            return new TrainingApprovalQueueRowDao
            {
                TrainingParticipantRequestId = GetInt(row, "TrainingParticipantRequestId"),
                TrainingInfoMasterId = GetInt(row, "TrainingInfoMasterId"),
                RequestedByUserId = GetInt(row, "RequestedByUserId"),
                RequestedByUserName = GetString(row, "RequestedByUserName"),
                ApprovalStatus = GetString(row, "ApprovalStatus"),
                CreatedAt = GetDate(row, "CreatedAt"),
                CurrentStep = GetInt(row, "CurrentStep"),
                TrainingName = GetString(row, "TrainingName"),
                VenuAndAddress = GetString(row, "VenuAndAddress"),
                ProgramId = GetInt(row, "ProgramId"),
                ProgramShortName = GetString(row, "ProgramShortName"),
                FromDate = GetDate(row, "FromDate"),
                ToDate = GetDate(row, "ToDate"),
                TrainingTeamMasterId = GetInt(row, "TrainingTeamMasterId"),
                TrainingTeamName = GetString(row, "TrainingTeamName"),
                ParticipantCount = GetInt(row, "ParticipantCount")
            };
        }

        private static TrainingApprovalParticipantRowDao MapParticipantRow(DataRow row)
        {
            return new TrainingApprovalParticipantRowDao
            {
                TrainingParticipantRequestId = GetInt(row, "TrainingParticipantRequestId"),
                ProviderId = GetInt(row, "ProviderId"),
                ProviderName = GetString(row, "ProviderName"),
                MobileNo = GetString(row, "MobileNo"),
                Program = GetString(row, "Program"),
                BasicTrainingDate = GetDate(row, "BasicTrainingDate"),
                Status = GetString(row, "Status")
            };
        }

        private static int GetInt(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return 0;
            }

            return Convert.ToInt32(row[columnName]);
        }

        private static string GetString(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return string.Empty;
            }

            return Convert.ToString(row[columnName]) ?? string.Empty;
        }

        private static DateTime? GetDate(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return null;
            }

            return Convert.ToDateTime(row[columnName]);
        }
    }
}
