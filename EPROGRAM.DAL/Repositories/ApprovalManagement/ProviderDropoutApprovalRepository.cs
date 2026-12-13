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
    public class ProviderDropoutApprovalRepository : IProviderDropoutApprovalRepository
    {
        private const string QueueSpName = "sp_GET_Web_ProviderDropoutApproval";
        private const string ApprovalActionSpName = "sp_Web_ProviderDropout_ApprovalAction";
        private readonly string _dbName = DataBase.CSTL_ERP_DB;

        public ProviderDropoutApprovalQueuePageDao GetApprovalQueue(int userId)
        {
            var result = new ProviderDropoutApprovalQueuePageDao();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(_dbName);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId)
                };

                DataTable? dt = db.GetDataTable(QueueSpName, param);
                db.SqlConnectionClose();

                if (dt == null)
                {
                    return result;
                }

                foreach (DataRow row in dt.Rows)
                {
                    result.Rows.Add(MapRow(row));
                }

                result.Rows = result.Rows.OrderByDescending(x => x.CreatedAt).ToList();
                return result;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool ProcessApprovalAction(int dropoutRequestId, int userId, string action, string? remarks)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(_dbName);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DropoutRequestId", dropoutRequestId),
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

        private static ProviderDropoutApprovalQueueRowDao MapRow(DataRow row)
        {
            return new ProviderDropoutApprovalQueueRowDao
            {
                DropoutRequestId = GetInt(row, "DropoutRequestId"),
                ProviderId = GetInt(row, "ProviderId"),
                ProviderCode = GetString(row, "ProviderCode"),
                DropoutReasonId = GetInt(row, "DropoutReasonId"),
                EffectiveDate = GetDate(row, "EffectiveDate"),
                ApprovalStatus = GetString(row, "ApprovalStatus"),
                RequestedByUserId = GetInt(row, "RequestedByUserId"),
                CreatedAt = GetDate(row, "CreatedAt"),
                CurrentStep = GetInt(row, "CurrentStep"),
                ProgramId = GetInt(row, "ProgramId"),
                ProgramName = GetString(row, "ProgramName"),
                ProviderName = GetString(row, "ProviderName"),
                MobileNoNorm = GetString(row, "MobileNo_Norm"),
                NID = GetString(row, "NID"),
                Email = GetString(row, "Email"),
                NetworkId = GetInt(row, "NetworkId"),
                ProviderTypeId = GetInt(row, "ProviderTypeId"),
                EmpType = GetString(row, "EmpType"),
                Gender = GetString(row, "Gender"),
                DateOfBirth = GetDate(row, "DateOfBirth"),
                PresentAddress = GetString(row, "PresentAddress"),
                Division = GetString(row, "Division"),
                District = GetString(row, "District"),
                Upazila = GetString(row, "Upazila"),
                UnionName = GetString(row, "UnionName"),
                DivisionId = GetInt(row, "DivisionId"),
                DistrictId = GetInt(row, "DistrictId"),
                UpazilaId = GetInt(row, "UpazilaId"),
                UnionId = GetInt(row, "UnionId"),
                WardOrMarket = GetString(row, "WardOrMarket"),
                Remarks = GetString(row, "Remarks"),
                RequestedByUserName = GetString(row, "RequestedByUserName"),
                DropoutReason = GetString(row, "DropoutReason"),
                Step1ApproverName = GetString(row, "Step1ApproverName"),
                Step1ActionAt = GetDate(row, "Step1ActionAt"),
                Step2ApproverName = GetString(row, "Step2ApproverName"),
                CanApprove = GetInt(row, "CanApprove") == 1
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
