using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Interfaces.ApprovalManagement;
using EPROGRAM.DAO.Entities.Provider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.Json;

namespace EPROGRAM.DAL.Repositories.ApprovalManagement
{
    public class ProviderUserAssignApprovalRepository : IProviderUserAssignApprovalRepository
    {
        private const string SpGetQueue = "sp_Provider_UserAssign_Approval_GetQueue";
        private const string SpApprove = "sp_Provider_UserAssign_Approval_Approve";
        private const string SpReject = "sp_Provider_UserAssign_Approval_Reject";
        private readonly string _dbName = DataBase.CSTL_ERP_DB;

        public List<ProviderUserAssignApprovalQueueRowDao> GetQueue(int? programId, int? loginUserId)
        {
            var list = new List<ProviderUserAssignApprovalQueueRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(_dbName);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable(SpGetQueue, param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProviderUserAssignApprovalQueueRowDao
                    {
                        ProviderUserAssignId = GetInt(row, "ProviderUserAssignId"),
                        TrainingInfoMasterId = GetNullableInt(row, "TrainingInfoMasterId"),
                        TrainingName = GetString(row, "TrainingName"),
                        ProgramId = GetInt(row, "ProgramId"),
                        ProgramName = GetString(row, "ProgramName"),
                        ProviderId = GetInt(row, "ProviderId"),
                        ProviderCode = GetString(row, "ProviderCode"),
                        ProviderName = GetString(row, "ProviderName"),
                        MobileNo = GetString(row, "MobileNo"),
                        PresentAddress = GetString(row, "PresentAddress"),
                        ThanaName = GetString(row, "ThanaName"),
                        DistrictName = GetString(row, "DistrictName"),
                        DivisionName = GetString(row, "DivisionName"),
                        LocationDisplay = GetString(row, "LocationDisplay"),
                        TrainingStatus = string.IsNullOrWhiteSpace(GetString(row, "TrainingStatus")) ? "Passed" : GetString(row, "TrainingStatus"),
                        ProposedUserId = GetInt(row, "ProposedUserId"),
                        ProposedUserName = GetString(row, "ProposedUserName"),
                        ProposedUserCode = GetString(row, "ProposedUserCode"),
                        ProposedUserDisplay = GetString(row, "ProposedUserDisplay"),
                        FinalUserId = GetNullableInt(row, "FinalUserId") ?? GetInt(row, "ProposedUserId"),
                        Status = GetString(row, "Status"),
                        EntryDateTime = GetDate(row, "EntryDateTime")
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

        public bool ApproveAssignments(int approvedByUserId, List<ProviderUserAssignApprovalItemRequest> items)
        {
            if (items == null || items.Count == 0) return false;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(_dbName);

            try
            {
                string json = JsonSerializer.Serialize(items);
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ApprovedByUserId", approvedByUserId),
                    new SqlParameter("@ApprovalsJson", json)
                };

                bool ok = db.UpdateData(SpApprove, param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool RejectAssignment(int approvedByUserId, int providerUserAssignId, string? remarks)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(_dbName);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ApprovedByUserId", approvedByUserId),
                    new SqlParameter("@ProviderUserAssignId", providerUserAssignId),
                    new SqlParameter("@Remarks", string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks.Trim())
                };

                bool ok = db.UpdateData(SpReject, param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static int GetInt(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return 0;
            return Convert.ToInt32(row[columnName]);
        }

        private static int? GetNullableInt(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return null;
            return Convert.ToInt32(row[columnName]);
        }

        private static string GetString(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return string.Empty;
            return Convert.ToString(row[columnName]) ?? string.Empty;
        }

        private static DateTime? GetDate(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return null;
            return Convert.ToDateTime(row[columnName]);
        }
    }
}
