using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ChecklistResponse;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.ChecklistResponse
{
    public class ChecklistResponseReportRepository
    {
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
                        ProgramId = row.Table.Columns.Contains("ProgramId") && row["ProgramId"] != DBNull.Value
                            ? Convert.ToInt32(row["ProgramId"])
                            : 0,
                        ProgramName = row.Table.Columns.Contains("ProgramName") && row["ProgramName"] != DBNull.Value
                            ? Convert.ToString(row["ProgramName"]) ?? string.Empty
                            : string.Empty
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
                        UserId = row.Table.Columns.Contains("UserId") && row["UserId"] != DBNull.Value
                            ? Convert.ToInt32(row["UserId"])
                            : 0,
                        UserName = row.Table.Columns.Contains("UserName") && row["UserName"] != DBNull.Value
                            ? Convert.ToString(row["UserName"]) ?? string.Empty
                            : string.Empty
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

        public List<string> GetUnionDDLByThana(int thanaId)
        {
            return GetSingleValueListByThana("sp_GetUnionDDL_ByThana_FromProviderMaster", thanaId);
        }

        public List<string> GetWardOrMarketDDLByThana(int thanaId)
        {
            return GetSingleValueListByThana("sp_GetWardOrMarketDDL_ByThana_FromProviderMaster", thanaId);
        }

        public List<ChecklistResponseReportDao> GetReportList(
            DateTime? fromDate,
            DateTime? toDate,
            int? programId,
            int? setId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            int? userId,
            string? visitType = null)
        {
            var list = new List<ChecklistResponseReportDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                string normalizedVisitType = string.IsNullOrWhiteSpace(visitType) ? "Visited" : visitType.Trim();

                var param = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@SetId", (object?)setId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@VisitType", normalizedVisitType)
                };

                DataTable? dt = db.GetDataTable("sp_GET_ProviderList_CheckList_Submission_Report", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapRow(row));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private List<string> GetSingleValueListByThana(string spName, int thanaId)
        {
            var list = new List<string>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ThanaId", thanaId)
                };

                DataTable? dt = db.GetDataTable(spName, param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    if (!row.Table.Columns.Contains("Value")) continue;
                    var value = row.Field<string>("Value");
                    if (string.IsNullOrWhiteSpace(value)) continue;
                    list.Add(value.Trim());
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private ChecklistResponseReportDao MapRow(DataRow row)
        {
            return new ChecklistResponseReportDao
            {
                SubmissionId = row.Table.Columns.Contains("SubmissionId") ? row.Field<int>("SubmissionId") : 0,
                ProviderId = row.Table.Columns.Contains("ProviderId") ? row.Field<int>("ProviderId") : 0,
                Code = row.Table.Columns.Contains("ProviderCode") ? row.Field<string>("ProviderCode") ?? string.Empty : string.Empty,
                ProviderName = row.Table.Columns.Contains("ProviderName") ? row.Field<string>("ProviderName") ?? string.Empty : string.Empty,
                AreaName = row.Table.Columns.Contains("AreaOfficeName") ? row.Field<string>("AreaOfficeName") ?? string.Empty : string.Empty,
                DivisionName = row.Table.Columns.Contains("Division") ? row.Field<string>("Division") ?? string.Empty : string.Empty,
                DistrictName = row.Table.Columns.Contains("District") ? row.Field<string>("District") ?? string.Empty : string.Empty,
                ThanaName = row.Table.Columns.Contains("Upazila") ? row.Field<string>("Upazila") ?? string.Empty : string.Empty,
                UnionName = row.Table.Columns.Contains("UnionName") ? row.Field<string>("UnionName") ?? string.Empty : string.Empty,
                MarketText = row.Table.Columns.Contains("WardOrMarket") ? row.Field<string>("WardOrMarket") ?? string.Empty : string.Empty,
                AddressText = row.Table.Columns.Contains("PresentAddress") ? row.Field<string>("PresentAddress") ?? string.Empty : string.Empty,
                Name = row.Table.Columns.Contains("Outlet") ? row.Field<string>("Outlet") ?? string.Empty : string.Empty,
                MobileNumber = row.Table.Columns.Contains("MobileNo") ? row.Field<string>("MobileNo") ?? string.Empty : string.Empty,
                FieldForceName = row.Table.Columns.Contains("UserName") ? row.Field<string>("UserName") ?? string.Empty : string.Empty,
                DivisionId = row.Table.Columns.Contains("DivisionId") ? row.Field<int?>("DivisionId") : null,
                DistrictId = row.Table.Columns.Contains("DistrictId") ? row.Field<int?>("DistrictId") : null,
                ThanaId = row.Table.Columns.Contains("ThanaId") ? row.Field<int?>("ThanaId") : null,
                UserId = row.Table.Columns.Contains("UserId") ? row.Field<int?>("UserId") : null,
                AreaOfficeId = row.Table.Columns.Contains("AreaOfficeId") ? row.Field<int?>("AreaOfficeId") : null,
                RegionalOfficeId = row.Table.Columns.Contains("RegionalOfficeId") ? row.Field<int?>("RegionalOfficeId") : null,
                DivisionalOfficeId = row.Table.Columns.Contains("DivisionalOfficeId") ? row.Field<int?>("DivisionalOfficeId") : null,
                SubmittedAt = row.Table.Columns.Contains("SubmittedAt") ? row.Field<DateTime?>("SubmittedAt") : null
            };
        }
    }
}
