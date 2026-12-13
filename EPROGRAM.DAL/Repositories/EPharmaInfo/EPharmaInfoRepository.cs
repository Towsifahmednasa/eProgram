using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.EPharmaInfo;

namespace EPROGRAM.DAL.Repositories.EPharmaInfo
{
    public class EPharmaInfoRepository
    {
        public (List<EPharmaInfoListRowDao> Rows, int Total) GetList(EPharmaInfoListFilterDao filter)
        {
            var rows = new List<EPharmaInfoListRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", SqlDbType.Date) { Value = (object?)filter.FromDate?.Date ?? DBNull.Value },
                    new SqlParameter("@ToDate", SqlDbType.Date) { Value = (object?)filter.ToDate?.Date ?? DBNull.Value }
                };

                DataTable? table = db.GetDataTable("Get_ePharma_Sales", parameters);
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

        private static EPharmaInfoListRowDao MapRow(DataRow row)
        {
            return new EPharmaInfoListRowDao
            {
                ProviderCode = GetString(row, "ProviderCode"),
                SalesDate = GetDateTime(row, "SalesDate"),
                Quantity = GetDecimal(row, "Quantity"),
                SalesAmount = GetDecimal(row, "SalesAmount")
            };
        }

        private static string GetString(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToString(row[column]) ?? string.Empty
                : string.Empty;
        }

        private static decimal? GetDecimal(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return null;

            var valStr = Convert.ToString(row[column])?.Trim();
            if (string.IsNullOrEmpty(valStr))
                return null;

            if (decimal.TryParse(valStr, out var val))
                return val;

            return null;
        }

        private static DateTime? GetDateTime(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToDateTime(row[column])
                : null;
        }
    }
}
