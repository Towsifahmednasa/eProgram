using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAO.Entities.Provider;

namespace EPROGRAM.DAL.Repositories.Provider
{
    /// <summary>
    /// Repository for retrieving Provider Report Detail rows and filter dropdown data.
    /// </summary>
    public class ProviderReportDetailRepository
    {
        private readonly ProviderMasterRepository _masterRepo;

        public ProviderReportDetailRepository()
        {
            _masterRepo = new ProviderMasterRepository();
        }

        public (List<ProviderReportDetailDao> Rows, int Total) GetList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            bool? isActive,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? loginUserId,
            int pageNo = 1,
            int pageSize = 10,
            bool isExport = false,
            string? searchText = null)
        {
            var list = new List<ProviderReportDetailDao>();
            int total = 0;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@IsActive", (object?)isActive ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value),
                    new SqlParameter("@PageNo", pageNo),
                    new SqlParameter("@PageSize", pageSize),
                    new SqlParameter("@IsExport", isExport),
                    new SqlParameter("@SearchText", (object?)searchText ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_ProviderReportDetail_GetList", param);
                if (dt == null || dt.Rows.Count == 0)
                {
                    db.SqlConnectionClose();
                    return (list, 0);
                }

                if (dt.Columns.Contains("TotalCount") && dt.Rows[0]["TotalCount"] != DBNull.Value)
                    total = Convert.ToInt32(dt.Rows[0]["TotalCount"]);
                else
                    total = dt.Rows.Count;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapRow(row));
                }

                db.SqlConnectionClose();
                return (list, total);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ProgramDDLDao> GetProgramProviderReportDDL()
        {
            var list = new List<ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_ProgramProviderRepor_DDL", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProgramDDLDao
                    {
                        ProgramId = ReadInt(row, "ProgramId") ?? 0,
                        ProgramName = ReadString(row, "ProgramName")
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

        public List<AuthUserDao> GetUserProviderReportDDL()
        {
            var list = new List<AuthUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_UserProviderRepor_DDL", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AuthUserDao
                    {
                        UserId = ReadInt(row, "UserId") ?? 0,
                        UserName = ReadString(row, "UserName")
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

        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId)
        {
            return _masterRepo.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId);
        }

        public ProviderEnrollmentDropdownDao GetPermittedDropdowns(int? loginUserId)
        {
            return _masterRepo.GetPermittedDropdowns(loginUserId);
        }

        private static ProviderReportDetailDao MapRow(DataRow row)
        {
            return new ProviderReportDetailDao
            {
                ProviderId = ReadInt(row, "ProviderId") ?? 0,
                ProviderOutletDetailId = ReadInt(row, "ProviderOutletDetailId") ?? 0,
                SalesOffice = ReadString(row, "SalesOffice"),
                PofName = ReadString(row, "PofName"),
                ThanaName = ReadString(row, "ThanaName"),
                DistMarketName = ReadString(row, "DistMarketName"),
                DistOutletName = ReadString(row, "DistOutletName"),
                DistOutletMobile = ReadString(row, "DistOutletMobile"),
                Code = ReadString(row, "Code"),
                EnrolledDate = ReadDateTime(row, "EnrolledDate"),
                DropDate = ReadDateTime(row, "DropDate"),
                DropReason = ReadString(row, "DropReason"),
                IsActive = row.Table.Columns.Contains("IsActive")
                    && row["IsActive"] != DBNull.Value
                    && Convert.ToBoolean(row["IsActive"])
            };
        }

        private static string ReadString(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return string.Empty;
            return Convert.ToString(row[columnName]) ?? string.Empty;
        }

        private static int? ReadInt(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return null;
            return Convert.ToInt32(row[columnName]);
        }

        private static DateTime? ReadDateTime(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return null;
            return Convert.ToDateTime(row[columnName]);
        }
    }
}

