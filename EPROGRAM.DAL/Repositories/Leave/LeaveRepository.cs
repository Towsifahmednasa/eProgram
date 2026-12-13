using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.Leave;
using EPROGRAM.DAO.Entities.ProgramManagement;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.Leave
{
    public class LeaveRepository
    {
        public List<LeaveListDao> GetLeaveList(int? userId, int? divisionalOfficeId, int? regionalOfficeId, int? areaOfficeId, int? programId, int? divisionId, int? districtId, int? thanaId, DateTime? fromDate, DateTime? toDate, string? approvalStatus)
        {
            var list = new List<LeaveListDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = BuildLeaveListParameters(userId, divisionalOfficeId, regionalOfficeId, areaOfficeId, fromDate, toDate, approvalStatus);
                param.Add(new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value));
                param.Add(new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value));
                param.Add(new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value));
                param.Add(new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value));

                DataTable? dt;
                try
                {
                    dt = db.GetDataTable("sp_GET_LeaveApplication_List", param);
                }
                catch (SqlException ex) when (ex.Number == 8144)
                {
                    db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                    dt = db.GetDataTable("sp_GET_LeaveApplication_List", BuildLeaveListParameters(userId, divisionalOfficeId, regionalOfficeId, areaOfficeId, fromDate, toDate, approvalStatus));
                }
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new LeaveListDao
                    {
                        LeaveId = GetInt(row, "LeaveId") ?? 0,
                        UserId = GetInt(row, "UserId"),
                        UserName = GetString(row, "UserName") ?? string.Empty,
                        UserCode = GetString(row, "UserCode"),
                        DesignationId = GetInt(row, "DesignationId"),
                        DesignationName = GetString(row, "DesignationName"),
                        LoginName = GetString(row, "LoginName"),
                        StartDate = GetDate(row, "StartDate"),
                        EndDate = GetDate(row, "EndDate"),
                        DurationDays = GetDecimal(row, "DurationDays"),
                        Reason = GetString(row, "Reason"),
                        ReturnDate = GetDate(row, "ReturnDate"),
                        LeaveAddress = GetString(row, "LeaveAddress"),
                        EmergencyContactNo = GetString(row, "EmergencyContactNo"),
                        Comments = GetString(row, "Comments"),
                        IsDraft = GetBool(row, "IsDraft"),
                        SubmittedAt = GetDate(row, "SubmittedAt"),
                        CreatedAt = GetDate(row, "CreatedAt"),
                        ApprovalStatusId = GetInt(row, "ApprovalStatusId"),
                        ApprovalStatus = GetString(row, "ApprovalStatus"),
                        ApprovalStatusValue = GetString(row, "ApprovalStatusValue"),
                        ApprovalStatusIsActive = GetBool(row, "ApprovalStatusIsActive"),
                        AreaOfficeId = GetInt(row, "AreaOfficeId"),
                        AreaOfficeName = GetString(row, "AreaOfficeName"),
                        RegionalOfficeId = GetInt(row, "RegionalOfficeId"),
                        RegionalOfficeName = GetString(row, "RegionalOfficeName"),
                        DivisionalOfficeId = GetInt(row, "DivisionalOfficeId"),
                        DivisionalOfficeName = GetString(row, "DivisionalOfficeName")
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

        private static List<SqlParameter> BuildLeaveListParameters(int? userId, int? divisionalOfficeId, int? regionalOfficeId, int? areaOfficeId, DateTime? fromDate, DateTime? toDate, string? approvalStatus)
        {
            return new List<SqlParameter>
            {
                new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                new SqlParameter("@ApprovalStatus", string.IsNullOrWhiteSpace(approvalStatus) ? (object)DBNull.Value : approvalStatus)
            };
        }

        public List<ProgramDDLDao> GetProgramDDL(int? loginUserId)
        {
            var list = new List<ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_PM_UserWiseProgram_DDL", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProgramDDLDao
                    {
                        ProgramId = GetInt(row, "ProgramId") ?? 0,
                        ProgramName = GetString(row, "ProgramName") ?? string.Empty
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

        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId)
        {
            var list = new List<AuthUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_GetProgramWiseUserDropdown", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AuthUserDao
                    {
                        UserId = GetInt(row, "UserId") ?? 0,
                        UserName = GetString(row, "UserName") ?? string.Empty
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

        private static DateTime? GetDate(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return null;
            var val = row[columnName];
            if (val is DateTime dt) return dt;
            if (val is string s && DateTime.TryParse(s, out var parsed)) return parsed;
            return null;
        }

        private static int? GetInt(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return null;
            var val = row[columnName];
            if (val is int i) return i;
            if (val is long l) return (int)l;
            if (val is short sh) return (int)sh;
            if (val is byte b) return (int)b;
            if (int.TryParse(Convert.ToString(val), out var parsed)) return parsed;
            return null;
        }

        private static decimal? GetDecimal(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return null;
            var val = row[columnName];
            if (val is decimal d) return d;
            if (val is double dbl) return (decimal)dbl;
            if (val is float f) return (decimal)f;
            if (decimal.TryParse(Convert.ToString(val), out var parsed)) return parsed;
            return null;
        }

        private static string? GetString(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return null;
            return Convert.ToString(row[columnName]);
        }

        private static bool? GetBool(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return null;
            var val = row[columnName];
            if (val is bool b) return b;
            if (val is int i) return i != 0;
            if (bool.TryParse(Convert.ToString(val), out var parsed)) return parsed;
            return null;
        }
    }
}
