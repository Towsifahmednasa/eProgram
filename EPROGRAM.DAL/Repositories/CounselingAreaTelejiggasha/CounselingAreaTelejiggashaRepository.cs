using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.CounselingAreaTelejiggasha;

namespace EPROGRAM.DAL.Repositories.CounselingAreaTelejiggasha
{
    public class CounselingAreaTelejiggashaRepository
    {
        public (List<CounselingAreaTelejiggashaListRowDao> Rows, int Total) GetList()
        {
            var list = new List<CounselingAreaTelejiggashaListRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_CounselingAreaTelejiggasha_GetList", new List<SqlParameter>());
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

        public List<string> GetCounselingAreaLookup()
        {
            return GetSingleColumnLookup("sp_CounselingAreaTelejiggasha_CounselingArea_DDL", "CounselingArea");
        }

        public List<string> GetMonthLookup()
        {
            return GetSingleColumnLookup("sp_MessagingStatusTelejiggasha_Month_DDL", "MonthName");
        }

        public List<string> GetYearLookup()
        {
            return GetSingleColumnLookup("sp_MessagingStatusTelejiggasha_Year_DDL", "Year");
        }

        public bool SaveExcelUpload(List<CounselingAreaTelejiggashaUploadRowDao> rows, int currentUserId, out int insertedCount)
        {
            insertedCount = 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var table = BuildUploadTable(rows);
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@Rows", SqlDbType.Structured) { TypeName = "dbo.CounselingAreaTelejiggashaUploadType", Value = table },
                    new SqlParameter("@EntryBy", currentUserId),
                    new SqlParameter("@InsertedCount", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool ok = db.SaveData("sp_CounselingAreaTelejiggasha_ExcelUpload_Save", param);
                db.SqlConnectionClose();

                if (param[2].Value != DBNull.Value)
                    insertedCount = Convert.ToInt32(param[2].Value);

                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(CounselingAreaTelejiggashaUpdateRowDao row, int currentUserId, out int affectedRows)
        {
            affectedRows = 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@CounselingAreaTelejiggashaId", row.CounselingAreaTelejiggashaId),
                    new SqlParameter("@CounselingArea", ToDbNullableString(row.CounselingArea)),
                    new SqlParameter("@MonthName", ToDbNullableString(row.MonthName)),
                    new SqlParameter("@Year", ToDbNullableString(row.Year)),
                    new SqlParameter("@CounselingCount", ToDbNullableString(row.CounselingCount)),
                    new SqlParameter("@UpdateBy", currentUserId),
                    new SqlParameter("@AffectedRows", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool ok = db.SaveData("sp_CounselingAreaTelejiggasha_Update", param);
                db.SqlConnectionClose();

                if (param[6].Value != DBNull.Value)
                    affectedRows = Convert.ToInt32(param[6].Value);

                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private List<string> GetSingleColumnLookup(string spName, string columnName)
        {
            var list = new List<string>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable(spName, new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    var value = Convert.ToString(row[columnName]);
                    if (!string.IsNullOrWhiteSpace(value))
                        list.Add(value.Trim());
                }

                return list.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private DataTable BuildUploadTable(List<CounselingAreaTelejiggashaUploadRowDao> rows)
        {
            var table = new DataTable();
            // TVP columns are matched by ordinal, so this order and these types
            // must match dbo.CounselingAreaTelejiggashaUploadType exactly.
            table.Columns.Add("Year", typeof(int));
            table.Columns.Add("MonthName", typeof(string));
            table.Columns.Add("CounselingArea", typeof(string));
            table.Columns.Add("CounselingCount", typeof(int));

            foreach (var row in rows)
            {
                var dr = table.NewRow();
                dr["Year"] = Convert.ToInt32(row.Year.Trim());
                dr["MonthName"] = ToDbNullableString(row.MonthName);
                dr["CounselingArea"] = ToDbNullableString(row.CounselingArea);
                dr["CounselingCount"] = Convert.ToInt32(row.CounselingCount.Trim());
                table.Rows.Add(dr);
            }

            return table;
        }

        private static object ToDbNullableString(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
        }

        private CounselingAreaTelejiggashaListRowDao MapRow(DataRow row)
        {
            return new CounselingAreaTelejiggashaListRowDao
            {
                CounselingAreaTelejiggashaId = row.Table.Columns.Contains("CounselingAreaTelejiggashaId") ? Convert.ToInt32(row["CounselingAreaTelejiggashaId"]) : 0,
                CounselingArea = row.Table.Columns.Contains("CounselingArea") ? Convert.ToString(row["CounselingArea"]) ?? string.Empty : string.Empty,
                MonthName = row.Table.Columns.Contains("MonthName") ? Convert.ToString(row["MonthName"]) ?? string.Empty : string.Empty,
                Year = row.Table.Columns.Contains("Year") && row["Year"] != DBNull.Value ? Convert.ToInt32(row["Year"]) : null,
                CounselingCount = row.Table.Columns.Contains("CounselingCount") && row["CounselingCount"] != DBNull.Value ? Convert.ToInt32(row["CounselingCount"]) : null
            };
        }
    }
}
