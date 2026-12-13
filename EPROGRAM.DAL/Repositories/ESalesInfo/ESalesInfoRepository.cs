using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ESalesInfo;

namespace EPROGRAM.DAL.Repositories.ESalesInfo
{
    public class ESalesInfoRepository
    {
        public (List<ESalesInfoListRowDao> Rows, int Total) GetList(ESalesInfoListFilterDao filter)
        {
            var rows = new List<ESalesInfoListRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", SqlDbType.Date) { Value = (object?)filter.FromDate?.Date ?? DBNull.Value },
                    new SqlParameter("@ToDate", SqlDbType.Date) { Value = (object?)filter.ToDate?.Date ?? DBNull.Value }
                };

                DataTable? table = db.GetDataTable("sp_ESalesInfo_GetList", parameters);
                db.SqlConnectionClose();

                if (table == null || table.Rows.Count == 0)
                    return (rows, 0);

                foreach (DataRow row in table.Rows)
                    rows.Add(MapRow(row));

                return (rows, rows.Count);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static ESalesInfoListRowDao MapRow(DataRow row)
        {
            return new ESalesInfoListRowDao
            {
                SalesSalesInfoId = GetInt(row, "SalesSalesInfoId") ?? 0,
                MemoDate = GetDateTime(row, "MemoDate"),
                OfficeCode = GetString(row, "OfficeCode"),
                Office = GetString(row, "Office"),
                TerritoryCode = GetString(row, "TerritoryCode"),
                Territory = GetString(row, "Territory"),
                SoId = GetString(row, "SOID"),
                So = GetString(row, "SO"),
                SoSapEmpCode = GetString(row, "SOSapEmpCode"),
                ProgramOfficer = GetString(row, "ProgramOfficer"),
                ProgramOfficerId = GetString(row, "ProgramOfficerID"),
                Product = GetString(row, "Product"),
                ProductCode = GetString(row, "ProductCode"),
                Qty = GetDecimal(row, "Qty"),
                Value = GetDecimal(row, "Value"),
                Unit = GetString(row, "Unit"),
                Code = GetString(row, "Code"),
                OutletId = GetString(row, "OutletId"),
                OutletName = GetString(row, "OutletName"),
                ProgramSales = GetString(row, "ProgramSales"),
                SystemName = GetString(row, "SystemName"),
                ProviderType = GetString(row, "ProviderType"),
                EntryDate = GetDateTime(row, "EntryDate"),
                Division = GetString(row, "division"),
                District = GetString(row, "district"),
                Thana = GetString(row, "thana"),
                OtherSales = GetInt(row, "other_sales")
            };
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
    }
}
