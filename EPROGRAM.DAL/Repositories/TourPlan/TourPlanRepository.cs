using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAO.Entities.TourPlan;

namespace EPROGRAM.DAL.Repositories.TourPlan
{
    public class TourPlanRepository
    {
        public List<TourPlanListDao> GetList(int? planYear, int? planMonth, int? userId, int? userRoleId, int? divisionalOfficeId, int? regionalOfficeId, int? areaOfficeId, int? programId, int? divisionId, int? districtId, int? thanaId, string? approvalStatus)
        {
            var list = new List<TourPlanListDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = BuildTourPlanListParameters(planYear, planMonth, userId, userRoleId, divisionalOfficeId, regionalOfficeId, areaOfficeId, approvalStatus);
                param.Add(new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value));
                param.Add(new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value));
                param.Add(new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value));
                param.Add(new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value));

                DataTable? dt;
                try
                {
                    dt = db.GetDataTable2("sp_TourPlan_GetList", param);
                }
                catch (SqlException ex) when (ex.Number == 8144)
                {
                    db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
                    dt = db.GetDataTable2("sp_TourPlan_GetList", BuildTourPlanListParameters(planYear, planMonth, userId, userRoleId, divisionalOfficeId, regionalOfficeId, areaOfficeId, approvalStatus));
                }
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new TourPlanListDao
                    {
                        TourPlanId = GetInt(row, "TourPlanId") ?? 0,
                        UserId = GetInt(row, "UserId") ?? 0,
                        UserCode = GetString(row, "UserCode") ?? string.Empty,
                        UserName = GetString(row, "UserName") ?? string.Empty,
                        DesignationName = GetString(row, "DesignationName") ?? string.Empty,
                        RoleName = GetString(row, "RoleName") ?? string.Empty,
                        PlanYear = GetInt(row, "PlanYear") ?? 0,
                        PlanMonth = GetInt(row, "PlanMonth") ?? 0,
                        Remarks = GetString(row, "Remarks") ?? string.Empty,
                        ApprovalStatus = GetString(row, "ApprovalStatus") ?? string.Empty,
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

        private static List<SqlParameter> BuildTourPlanListParameters(int? planYear, int? planMonth, int? userId, int? userRoleId, int? divisionalOfficeId, int? regionalOfficeId, int? areaOfficeId, string? approvalStatus)
        {
            return new List<SqlParameter>
            {
                new SqlParameter("@PlanYear", (object?)planYear ?? DBNull.Value),
                new SqlParameter("@PlanMonth", (object?)planMonth ?? DBNull.Value),
                new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                new SqlParameter("@UserRoleId", (object?)userRoleId ?? DBNull.Value),
                new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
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

        public List<AuthRoleDao> GetRoleLookup()
        {
            var list = new List<AuthRoleDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable2("sp_Auth_Role_GetAll", null);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AuthRoleDao
                    {
                        RoleId = GetInt(row, "RoleId") ?? 0,
                        RoleName = GetString(row, "RoleName") ?? string.Empty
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

        public List<string> GetApprovalStatusLookup()
        {
            var list = new List<string>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable2("sp_TourPlan_GetApprovalStatus", null);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    var status = GetString(row, "ApprovalStatus");
                    if (!string.IsNullOrWhiteSpace(status))
                        list.Add(status.Trim());
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<TourPlanDetailDao> GetDetails(int tourPlanId)
        {
            var list = new List<TourPlanDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@TourPlanId", tourPlanId)
                };

                DataTable? dt = db.GetDataTable2("sp_TourPlan_GetDetails", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new TourPlanDetailDao
                    {
                        PlanDate = GetDate(row, "PlanDate"),
                        ProviderId = GetInt(row, "ProviderId"),
                        ProviderCode = GetString(row, "ProviderCode") ?? string.Empty,
                        ProviderName = GetString(row, "ProviderName") ?? string.Empty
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

        private static string? GetString(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return null;
            return Convert.ToString(row[columnName]);
        }

        private static DateTime? GetDate(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row.IsNull(columnName)) return null;
            var val = row[columnName];
            if (val is DateTime dt) return dt;
            if (val is string s && DateTime.TryParse(s, out var parsed)) return parsed;
            return null;
        }
    }
}
