using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.EdmsReport;
using EPROGRAM.DAO.Entities.Provider;

namespace EPROGRAM.DAL.Repositories.EdmsReport
{
    public class EdmsSummaryReportRepository
    {
        public (List<ProviderReportDetailDao> Rows, int Total) GetProviderReportDetailList(EdmsReportFilterDao filter, int? loginUserId)
        {
            var list = new List<ProviderReportDetailDao>();
            int total = 0;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int? divisionId = null;
                if (!string.IsNullOrWhiteSpace(filter.Division))
                {
                    var dtDiv = db.GetDataTable("SELECT TOP 1 DivisionId FROM dbo.tbl_Geo_Division WITH (NOLOCK) WHERE DivisionName = @Name",
                        new List<SqlParameter> { new SqlParameter("@Name", filter.Division.Trim()) });
                    if (dtDiv != null && dtDiv.Rows.Count > 0 && dtDiv.Rows[0][0] != DBNull.Value)
                        divisionId = Convert.ToInt32(dtDiv.Rows[0][0]);
                }

                int? districtId = null;
                if (!string.IsNullOrWhiteSpace(filter.District))
                {
                    var dtDis = db.GetDataTable("SELECT TOP 1 DistrictId FROM dbo.tbl_Geo_District WITH (NOLOCK) WHERE DistrictName = @Name",
                        new List<SqlParameter> { new SqlParameter("@Name", filter.District.Trim()) });
                    if (dtDis != null && dtDis.Rows.Count > 0 && dtDis.Rows[0][0] != DBNull.Value)
                        districtId = Convert.ToInt32(dtDis.Rows[0][0]);
                }

                int? thanaId = null;
                if (!string.IsNullOrWhiteSpace(filter.Thana))
                {
                    var dtTh = db.GetDataTable("SELECT TOP 1 ThanaId FROM dbo.tbl_Geo_Thana WITH (NOLOCK) WHERE ThanaName = @Name",
                        new List<SqlParameter> { new SqlParameter("@Name", filter.Thana.Trim()) });
                    if (dtTh != null && dtTh.Rows.Count > 0 && dtTh.Rows[0][0] != DBNull.Value)
                        thanaId = Convert.ToInt32(dtTh.Rows[0][0]);
                }

                int? poUserId = null;
                if (!string.IsNullOrWhiteSpace(filter.ProgramOfficerId))
                {
                    if (int.TryParse(filter.ProgramOfficerId.Trim(), out int parsedId))
                    {
                        poUserId = parsedId;
                    }
                    else
                    {
                        var dtPo = db.GetDataTable("SELECT TOP 1 UserId FROM dbo.tbl_Auth_User WITH (NOLOCK) WHERE UserCode = @Code OR UserName = @Code",
                            new List<SqlParameter> { new SqlParameter("@Code", filter.ProgramOfficerId.Trim()) });
                        if (dtPo != null && dtPo.Rows.Count > 0 && dtPo.Rows[0][0] != DBNull.Value)
                            poUserId = Convert.ToInt32(dtPo.Rows[0][0]);
                    }
                }

                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)filter.ProgramId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)filter.FromDate?.Date ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)filter.ToDate?.Date ?? DBNull.Value),
                    new SqlParameter("@IsActive", DBNull.Value),
                    new SqlParameter("@UserId", (object?)poUserId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value),
                    new SqlParameter("@PageNo", filter.PageNumber),
                    new SqlParameter("@PageSize", filter.PageSize),
                    new SqlParameter("@IsExport", filter.IsExport),
                    new SqlParameter("@SearchText", string.IsNullOrWhiteSpace(filter.SearchText) ? DBNull.Value : (object)filter.SearchText.Trim())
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
                    list.Add(new ProviderReportDetailDao
                    {
                        ProviderId = GetInt(row, "ProviderId") ?? 0,
                        ProviderOutletDetailId = GetInt(row, "ProviderOutletDetailId") ?? 0,
                        SalesOffice = GetString(row, "SalesOffice"),
                        PofName = GetString(row, "PofName"),
                        ThanaName = GetString(row, "ThanaName"),
                        DistMarketName = GetString(row, "DistMarketName"),
                        DistOutletName = GetString(row, "DistOutletName"),
                        DistOutletMobile = GetString(row, "DistOutletMobile"),
                        Code = GetString(row, "Code"),
                        EnrolledDate = GetDateTime(row, "EnrolledDate"),
                        DropDate = GetDateTime(row, "DropDate"),
                        DropReason = GetString(row, "DropReason"),
                        IsActive = row.Table.Columns.Contains("IsActive") && row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"])
                    });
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

        public List<EdmsSummaryRawRowDao> GetSummaryRawList(EdmsReportFilterDao filter)
        {
            var rows = new List<EdmsSummaryRawRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", SqlDbType.Date) { Value = (object?)filter.FromDate?.Date ?? DBNull.Value },
                    new SqlParameter("@ToDate", SqlDbType.Date) { Value = (object?)filter.ToDate?.Date ?? DBNull.Value },
                    new SqlParameter("@Division", SqlDbType.NVarChar, 250) { Value = string.IsNullOrWhiteSpace(filter.Division) ? DBNull.Value : (object)filter.Division.Trim() },
                    new SqlParameter("@District", SqlDbType.NVarChar, 250) { Value = string.IsNullOrWhiteSpace(filter.District) ? DBNull.Value : (object)filter.District.Trim() },
                    new SqlParameter("@Thana", SqlDbType.NVarChar, 250) { Value = string.IsNullOrWhiteSpace(filter.Thana) ? DBNull.Value : (object)filter.Thana.Trim() },
                    new SqlParameter("@ProgramId", SqlDbType.Int) { Value = (object?)filter.ProgramId ?? DBNull.Value },
                    new SqlParameter("@ProgramOfficerId", SqlDbType.NVarChar, 100) { Value = string.IsNullOrWhiteSpace(filter.ProgramOfficerId) ? DBNull.Value : (object)filter.ProgramOfficerId.Trim() }
                };

                DataTable? table = db.GetDataTable("sp_EdmsReport_GetSummaryList", parameters);
                db.SqlConnectionClose();

                if (table == null || table.Rows.Count == 0)
                    return rows;

                int ordSalesOffice = table.Columns.IndexOf("SalesOffice");
                int ordName = table.Columns.IndexOf("Name");
                int ordThana = table.Columns.IndexOf("Thana");
                int ordMarket = table.Columns.IndexOf("Market");
                int ordOutlet = table.Columns.IndexOf("Outlet");
                int ordOutletMobile = table.Columns.IndexOf("OutletMobile");
                int ordCode = table.Columns.IndexOf("Code");
                int ordProduct = table.Columns.IndexOf("Product");
                int ordProductCode = table.Columns.IndexOf("ProductCode");
                int ordTotalVolume = table.Columns.IndexOf("TotalVolume");
                int ordTotalValue = table.Columns.IndexOf("TotalValue");

                rows = new List<EdmsSummaryRawRowDao>(table.Rows.Count);

                foreach (DataRow row in table.Rows)
                {
                    rows.Add(new EdmsSummaryRawRowDao
                    {
                        SalesOffice = ordSalesOffice >= 0 && row[ordSalesOffice] != DBNull.Value ? row[ordSalesOffice].ToString()! : string.Empty,
                        Name = ordName >= 0 && row[ordName] != DBNull.Value ? row[ordName].ToString()! : string.Empty,
                        Thana = ordThana >= 0 && row[ordThana] != DBNull.Value ? row[ordThana].ToString()! : string.Empty,
                        Market = ordMarket >= 0 && row[ordMarket] != DBNull.Value ? row[ordMarket].ToString()! : string.Empty,
                        Outlet = ordOutlet >= 0 && row[ordOutlet] != DBNull.Value ? row[ordOutlet].ToString()! : string.Empty,
                        OutletMobile = ordOutletMobile >= 0 && row[ordOutletMobile] != DBNull.Value ? row[ordOutletMobile].ToString()! : string.Empty,
                        Code = ordCode >= 0 && row[ordCode] != DBNull.Value ? row[ordCode].ToString()! : string.Empty,
                        Product = ordProduct >= 0 && row[ordProduct] != DBNull.Value ? row[ordProduct].ToString()! : string.Empty,
                        ProductCode = ordProductCode >= 0 && row[ordProductCode] != DBNull.Value ? row[ordProductCode].ToString()! : string.Empty,
                        TotalVolume = ordTotalVolume >= 0 && row[ordTotalVolume] != DBNull.Value ? Convert.ToDecimal(row[ordTotalVolume]) : 0m,
                        TotalValue = ordTotalValue >= 0 && row[ordTotalValue] != DBNull.Value ? Convert.ToDecimal(row[ordTotalValue]) : 0m
                    });
                }

                return rows;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<EdmsDropdownOptionDao> GetDivisions()
        {
            var list = new List<EdmsDropdownOptionDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? table = db.GetDataTable("sp_EdmsReport_GetDivisions", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (table == null || table.Rows.Count == 0)
                    return list;

                foreach (DataRow row in table.Rows)
                {
                    string div = GetString(row, "DivisionName");
                    if (!string.IsNullOrWhiteSpace(div))
                    {
                        list.Add(new EdmsDropdownOptionDao { Value = div, Text = div });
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

        public List<EdmsDropdownOptionDao> GetDistricts(string? division)
        {
            var list = new List<EdmsDropdownOptionDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Division", SqlDbType.NVarChar, 250) { Value = string.IsNullOrWhiteSpace(division) ? DBNull.Value : (object)division.Trim() }
                };

                DataTable? table = db.GetDataTable("sp_EdmsReport_GetDistricts", parameters);
                db.SqlConnectionClose();

                if (table == null || table.Rows.Count == 0)
                    return list;

                foreach (DataRow row in table.Rows)
                {
                    string dis = GetString(row, "DistrictName");
                    if (!string.IsNullOrWhiteSpace(dis))
                    {
                        list.Add(new EdmsDropdownOptionDao { Value = dis, Text = dis });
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

        public List<EdmsDropdownOptionDao> GetThanas(string? district)
        {
            var list = new List<EdmsDropdownOptionDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@District", SqlDbType.NVarChar, 250) { Value = string.IsNullOrWhiteSpace(district) ? DBNull.Value : (object)district.Trim() }
                };

                DataTable? table = db.GetDataTable("sp_EdmsReport_GetThanas", parameters);
                db.SqlConnectionClose();

                if (table == null || table.Rows.Count == 0)
                    return list;

                foreach (DataRow row in table.Rows)
                {
                    string th = GetString(row, "ThanaName");
                    if (!string.IsNullOrWhiteSpace(th))
                    {
                        list.Add(new EdmsDropdownOptionDao { Value = th, Text = th });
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

        public List<EdmsDropdownOptionDao> GetPrograms()
        {
            var list = new List<EdmsDropdownOptionDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? table = db.GetDataTable("sp_EdmsReport_GetPrograms", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (table == null || table.Rows.Count == 0)
                    return list;

                foreach (DataRow row in table.Rows)
                {
                    string pId = (row["ProgramId"]?.ToString() ?? string.Empty).Trim();
                    string pName = (row["ProgramName"]?.ToString() ?? string.Empty).Trim();
                    if (!string.IsNullOrWhiteSpace(pId))
                    {
                        list.Add(new EdmsDropdownOptionDao { Value = pId, Text = pName });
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

        public List<EdmsDropdownOptionDao> GetProgramOfficers()
        {
            var list = new List<EdmsDropdownOptionDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? table = db.GetDataTable("sp_EdmsReport_GetProgramOfficers", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (table == null || table.Rows.Count == 0)
                    return list;

                foreach (DataRow row in table.Rows)
                {
                    string poVal = (row["Value"]?.ToString() ?? string.Empty).Trim();
                    string poText = (row["Text"]?.ToString() ?? string.Empty).Trim();
                    if (!string.IsNullOrWhiteSpace(poVal))
                    {
                        list.Add(new EdmsDropdownOptionDao { Value = poVal, Text = poText });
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

        private static string GetString(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToString(row[column]) ?? string.Empty
                : string.Empty;
        }

        private static int? GetInt(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToInt32(row[column])
                : null;
        }

        private static decimal? GetDecimal(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToDecimal(row[column])
                : null;
        }

        private static DateTime? GetDateTime(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToDateTime(row[column])
                : null;
        }

        public (List<ProviderReportSummaryDao> Rows, int Total) GetProviderSummaryList(EdmsReportFilterDao filter, int? loginUserId)
        {
            var list = new List<ProviderReportSummaryDao>();
            int total = 0;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int? divisionId = null;
                if (!string.IsNullOrWhiteSpace(filter.Division))
                {
                    var dtDiv = db.GetDataTable("SELECT TOP 1 DivisionId FROM dbo.tbl_Geo_Division WITH (NOLOCK) WHERE DivisionName = @Name",
                        new List<SqlParameter> { new SqlParameter("@Name", filter.Division.Trim()) });
                    if (dtDiv != null && dtDiv.Rows.Count > 0 && dtDiv.Rows[0][0] != DBNull.Value)
                        divisionId = Convert.ToInt32(dtDiv.Rows[0][0]);
                }

                int? districtId = null;
                if (!string.IsNullOrWhiteSpace(filter.District))
                {
                    var dtDis = db.GetDataTable("SELECT TOP 1 DistrictId FROM dbo.tbl_Geo_District WITH (NOLOCK) WHERE DistrictName = @Name",
                        new List<SqlParameter> { new SqlParameter("@Name", filter.District.Trim()) });
                    if (dtDis != null && dtDis.Rows.Count > 0 && dtDis.Rows[0][0] != DBNull.Value)
                        districtId = Convert.ToInt32(dtDis.Rows[0][0]);
                }

                int? thanaId = null;
                if (!string.IsNullOrWhiteSpace(filter.Thana))
                {
                    var dtTh = db.GetDataTable("SELECT TOP 1 ThanaId FROM dbo.tbl_Geo_Thana WITH (NOLOCK) WHERE ThanaName = @Name",
                        new List<SqlParameter> { new SqlParameter("@Name", filter.Thana.Trim()) });
                    if (dtTh != null && dtTh.Rows.Count > 0 && dtTh.Rows[0][0] != DBNull.Value)
                        thanaId = Convert.ToInt32(dtTh.Rows[0][0]);
                }

                int? poUserId = null;
                if (!string.IsNullOrWhiteSpace(filter.ProgramOfficerId))
                {
                    if (int.TryParse(filter.ProgramOfficerId.Trim(), out int parsedId))
                    {
                        poUserId = parsedId;
                    }
                    else
                    {
                        var dtPo = db.GetDataTable("SELECT TOP 1 UserId FROM dbo.tbl_Auth_User WITH (NOLOCK) WHERE UserCode = @Code OR UserName = @Code",
                            new List<SqlParameter> { new SqlParameter("@Code", filter.ProgramOfficerId.Trim()) });
                        if (dtPo != null && dtPo.Rows.Count > 0 && dtPo.Rows[0][0] != DBNull.Value)
                            poUserId = Convert.ToInt32(dtPo.Rows[0][0]);
                    }
                }

                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)filter.ProgramId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)filter.FromDate?.Date ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)filter.ToDate?.Date ?? DBNull.Value),
                    new SqlParameter("@IsActive", DBNull.Value),
                    new SqlParameter("@UserId", (object?)poUserId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value),
                    new SqlParameter("@PageNo", filter.PageNumber),
                    new SqlParameter("@PageSize", filter.PageSize),
                    new SqlParameter("@IsExport", filter.IsExport),
                    new SqlParameter("@SearchText", string.IsNullOrWhiteSpace(filter.SearchText) ? DBNull.Value : (object)filter.SearchText.Trim())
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
                    list.Add(new ProviderReportSummaryDao
                    {
                        AreaOfficeId = GetInt(row, "AreaOfficeId") ?? 0,
                        SalesOffice = GetString(row, "SalesOffice"),
                        UserId = GetInt(row, "UserId") ?? 0,
                        PofName = GetString(row, "PofName"),
                        ThanaId = GetInt(row, "ThanaId") ?? 0,
                        ThanaName = GetString(row, "ThanaName"),
                        ActiveProvider = GetInt(row, "ActiveProvider") ?? 0,
                        VisitedProvider = GetInt(row, "VisitedProvider") ?? 0,
                        TotalVisit = GetInt(row, "TotalVisit") ?? 0,
                        TotalRevenue = GetDecimal(row, "TotalRevenue") ?? 0m,
                        Cyp = GetDecimal(row, "Cyp") ?? 0m
                    });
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
    }
}
