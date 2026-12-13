using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Attendance;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.ProgramManagement;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.Attendance
{
    public class AttendanceRepository
    {
        public List<AttendanceListDao> GetAttendanceList(
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            DateTime? fromDate,
            DateTime? toDate,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? loginUserId,
            int? programId = null)
        {
            var list = new List<AttendanceListDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value),
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value)
                };

                DataTable? dt;
                try
                {
                    dt = db.GetDataTable("Get_Attendance_List", param);
                }
                catch (SqlException ex) when (ex.Number == 8144)
                {
                    db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                    var legacyParam = new List<SqlParameter>
                    {
                        new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                        new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                        new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                        new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                        new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                        new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                        new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value)
                    };
                    dt = db.GetDataTable("Get_Attendance_List", legacyParam);
                }
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AttendanceListDao
                    {
                        AttendanceId = GetInt(row, "AttendanceId") ?? 0,
                        UserId = GetInt(row, "UserId"),
                        UserName = GetString(row, "UserName"),
                        UserCode = GetString(row, "UserCode"),
                        DesignationId = GetInt(row, "DesignationId"),
                        DesignationName = GetString(row, "DesignationName"),
                        PunchInTime = GetDate(row, "PunchInTime"),
                        PInLat = GetString(row, "PInLat"),
                        PInLog = GetString(row, "PInLog"),
                        PunchOutTime = GetDate(row, "PunchOutTime"),
                        POutLat = GetString(row, "POutLat"),
                        POutLog = GetString(row, "POutLog"),
                        POutRemarks = GetString(row, "POutRemarks"),
                        AttendanceDate = GetDate(row, "AttendanceDate"),
                        PINCreatedDateTime = GetDate(row, "PINCreatedDateTime"),
                        POUTCreatedDateTime = GetDate(row, "POUTCreatedDateTime"),
                        ApprovalStatusId = GetInt(row, "ApprovalStatusId"),
                        ApprovalStatus = GetString(row, "ApprovalStatus"),
                        ApprovalStatusValue = GetString(row, "ApprovalStatusValue"),
                        ShiftId = GetInt(row, "ShiftId"),
                        UserRoleId = GetInt(row, "UserRoleID"),
                        ApprovedBy = GetInt(row, "ApprovedBy"),
                        ApprovedDate = GetDate(row, "ApprovedDate"),
                        AttType = GetString(row, "AttType"),
                        AttAddress = GetString(row, "OutAddress") ?? GetString(row, "AttAddress"),
                        InAddress = GetString(row, "InAddress") ?? GetString(row, "AttAddress"),
                        OutAddress = GetString(row, "OutAddress"),
                        Image = GetString(row, "Image"),
                        PunchOutImage = GetString(row, "PunchOutImage")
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

        public List<ApprovalStatusDao> GetApprovalStatuses()
        {
            var list = new List<ApprovalStatusDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_ApprovalStatusAll");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ApprovalStatusDao
                    {
                        ApprovalStatusId = GetInt(row, "ApprovalStatusId") ?? 0,
                        WebApprovalStatus = GetString(row, "WebApprovalStatus") ?? string.Empty,
                        ApprovalStatusValue = GetString(row, "ApprovalStatusValue") ?? string.Empty,
                        IsActive = GetBool(row, "IsActive")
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

            if (val is string s && DateTime.TryParse(s, out var parsed))
                return parsed;

            return null;
        }

        private static string? GetString(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return null;
            return Convert.ToString(row[columnName]);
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

        private static bool GetBool(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return false;
            var val = row[columnName];
            if (val is bool b) return b;
            if (val is int i) return i != 0;
            if (bool.TryParse(Convert.ToString(val), out var parsed)) return parsed;
            return false;
        }
    }
}
