using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Interfaces.BlueStarMonthlyServicePerformance;
using EPROGRAM.DAO.Entities.BlueStarMonthlyServicePerformance;

namespace EPROGRAM.DAL.Repositories.BlueStarMonthlyServicePerformance
{
    public class BlueStarMonthlyServicePerformanceRepository : IBlueStarMonthlyServicePerformanceRepository
    {
        public (List<BlueStarMonthlyServicePerformanceListRowDao> Rows, int Total) GetList()
        {
            var list = new List<BlueStarMonthlyServicePerformanceListRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable dt = db.GetDataTable("sp_BlueStarMonthlyServicePerformanceTrend_List", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return (list, 0);

                foreach (DataRow row in dt.Rows)
                    list.Add(MapRow(row));

                return (list, list.Count);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool SaveExcelUpload(List<BlueStarMonthlyServicePerformanceUploadRowDao> rows, out int insertedCount)
        {
            insertedCount = 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var table = BuildUploadTable(rows);
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@Rows", SqlDbType.Structured)
                    {
                        TypeName = "dbo.BlueStarMonthlyServicePerformanceTrendUploadType",
                        Value = table
                    },
                    new SqlParameter("@InsertedCount", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool ok = db.SaveData("sp_BlueStarMonthlyServicePerformanceTrend_ExcelUpload_Save", param);
                db.SqlConnectionClose();

                if (param[1].Value != DBNull.Value)
                    insertedCount = Convert.ToInt32(param[1].Value);

                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<string> GetProgramCodeLookup()
        {
            var list = new List<string>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable dt = db.GetDataTable("sp_BlueStarMonthlyServicePerformanceTrend_ProgramCodeLookup", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    var value = row.Table.Columns.Contains("ProgramCode")
                        ? (row.Field<string>("ProgramCode") ?? string.Empty).Trim()
                        : string.Empty;

                    if (!string.IsNullOrWhiteSpace(value))
                        list.Add(value);
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static DataTable BuildUploadTable(List<BlueStarMonthlyServicePerformanceUploadRowDao> rows)
        {
            var table = new DataTable();
            table.Columns.Add("ProgramCode", typeof(string));
            table.Columns.Add("Date", typeof(DateTime));
            table.Columns.Add("Quantity", typeof(string));
            table.Columns.Add("ServiceName", typeof(string));

            foreach (var row in rows)
            {
                var dr = table.NewRow();
                dr["ProgramCode"] = ToDbNullableString(row.ProgramCode);
                dr["Date"] = row.Date.HasValue ? row.Date.Value : DBNull.Value;
                dr["Quantity"] = ToDbNullableString(row.Quantity);
                dr["ServiceName"] = ToDbNullableString(row.ServiceName);
                table.Rows.Add(dr);
            }

            return table;
        }

        private static object ToDbNullableString(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
        }

        private static BlueStarMonthlyServicePerformanceListRowDao MapRow(DataRow row)
        {
            return new BlueStarMonthlyServicePerformanceListRowDao
            {
                MonthlyServicePerformanceTrendId = row.Table.Columns.Contains("MonthlyServicePerformanceTrendId")
                    ? row.Field<int>("MonthlyServicePerformanceTrendId")
                    : 0,
                ProgramCode = row.Table.Columns.Contains("ProgramCode")
                    ? (row.Field<string>("ProgramCode") ?? string.Empty)
                    : string.Empty,
                Date = row.Table.Columns.Contains("Date")
                    ? row.Field<DateTime?>("Date")
                    : null,
                Quantity = row.Table.Columns.Contains("Quantity")
                    ? Convert.ToString(row["Quantity"]) ?? string.Empty
                    : string.Empty,
                ServiceName = row.Table.Columns.Contains("ServiceName")
                    ? (row.Field<string>("ServiceName") ?? string.Empty)
                    : string.Empty
            };
        }
    }
}
