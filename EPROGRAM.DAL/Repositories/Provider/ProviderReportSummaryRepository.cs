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
    /// Repository for retrieving Provider Report Summary data and filter dropdowns.
    /// </summary>
    public class ProviderReportSummaryRepository
    {
        private readonly ProviderMasterRepository _masterRepo;

        public ProviderReportSummaryRepository()
        {
            _masterRepo = new ProviderMasterRepository();
        }

        public (List<ProviderReportSummaryDao> Rows, int Total) GetList(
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
            var list = new List<ProviderReportSummaryDao>();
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

                DataTable? dt = db.GetDataTable("sp_ProviderReportSummary_GetList", param);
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
                        ProgramId = ReadInt(row, "ProgramId"),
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
                        UserId = ReadInt(row, "UserId"),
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

        private static ProviderReportSummaryDao MapRow(DataRow row)
        {
            return new ProviderReportSummaryDao
            {
                AreaOfficeId = ReadInt(row, "AreaOfficeId"),
                SalesOffice = ReadString(row, "SalesOffice"),
                UserId = ReadInt(row, "UserId"),
                PofName = ReadString(row, "PofName"),
                ThanaId = ReadInt(row, "ThanaId"),
                ThanaName = ReadString(row, "ThanaName"),
                ActiveProvider = ReadInt(row, "ActiveProvider"),
                VisitedProvider = ReadInt(row, "VisitedProvider"),
                TotalVisit = ReadInt(row, "TotalVisit"),
                TotalRevenue = ReadDecimal(row, "TotalRevenue"),
                Cyp = ReadDecimal(row, "Cyp")
            };
        }

        private static string ReadString(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return string.Empty;
            return Convert.ToString(row[columnName]) ?? string.Empty;
        }

        private static int ReadInt(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return 0;
            return Convert.ToInt32(row[columnName]);
        }

        private static decimal ReadDecimal(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return 0m;
            return Convert.ToDecimal(row[columnName]);
        }
    }
}

