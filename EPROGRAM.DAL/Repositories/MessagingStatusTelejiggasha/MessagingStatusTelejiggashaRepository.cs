using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.MessagingStatusTelejiggasha;

namespace EPROGRAM.DAL.Repositories.MessagingStatusTelejiggasha
{
    public class MessagingStatusTelejiggashaRepository
    {
        public (List<MessagingStatusTelejiggashaListRowDao> Rows, int Total) GetList()
        {
            var list = new List<MessagingStatusTelejiggashaListRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_MessagingStatusTelejiggasha_GetList", new List<SqlParameter>());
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

        public List<string> GetProgramShortNameLookup()
        {
            return GetSingleColumnLookup("sp_MessagingStatusTelejiggasha_ProgramShortNameValidation_DDL", "NetworkName");
        }

        public List<string> GetTypeOfSMSLookup()
        {
            return GetSingleColumnLookup("sp_MessagingStatusTelejiggasha_TypeOfSMS_DDL", "TypeOfSMSName");
        }

        public List<string> GetMonthLookup()
        {
            return GetSingleColumnLookup("sp_MessagingStatusTelejiggasha_Month_DDL", "MonthName");
        }

        public List<string> GetYearLookup()
        {
            return GetSingleColumnLookup("sp_MessagingStatusTelejiggasha_Year_DDL", "Year");
        }

        public bool SaveExcelUpload(List<MessagingStatusTelejiggashaUploadRowDao> rows, int currentUserId, out int insertedCount)
        {
            insertedCount = 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var table = BuildUploadTable(rows);
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@Rows", SqlDbType.Structured) { TypeName = "dbo.MessagingStatusTelejiggashaUploadType", Value = table },
                    new SqlParameter("@EntryBy", currentUserId),
                    new SqlParameter("@InsertedCount", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool ok = db.SaveData("sp_MessagingStatusTelejiggasha_ExcelUpload_Save", param);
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

        public bool Update(MessagingStatusTelejiggashaUpdateRowDao row, int currentUserId, out int affectedRows)
        {
            affectedRows = 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@MessagingStatusId", row.MessagingStatusTelejiggashaId),
                    new SqlParameter("@ProgramName", ToDbNullableString(row.ProgramName)),
                    new SqlParameter("@MonthName", ToDbNullableString(row.MonthName)),
                    new SqlParameter("@Year", ToDbNullableString(row.Year)),
                    new SqlParameter("@MessageCount", ToDbNullableString(row.MessageCount)),
                    new SqlParameter("@UpdateBy", currentUserId),
                    new SqlParameter("@AffectedRows", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool ok = db.SaveData("sp_MessagingStatusTelejiggasha_Update", param);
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

        private DataTable BuildUploadTable(List<MessagingStatusTelejiggashaUploadRowDao> rows)
        {
            var table = new DataTable();
            table.Columns.Add("Year", typeof(int));
            table.Columns.Add("MonthName", typeof(string));
            table.Columns.Add("ProgramName", typeof(string));
            table.Columns.Add("MessageCount", typeof(int));

            foreach (var row in rows)
            {
                var dr = table.NewRow();
                dr["Year"] = Convert.ToInt32(row.Year.Trim());
                dr["MonthName"] = ToDbNullableString(row.MonthName);
                dr["ProgramName"] = ToDbNullableString(row.ProgramName);
                dr["MessageCount"] = Convert.ToInt32(row.MessageCount.Trim());
                table.Rows.Add(dr);
            }

            return table;
        }

        private static object ToDbNullableString(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
        }

        private MessagingStatusTelejiggashaListRowDao MapRow(DataRow row)
        {
            return new MessagingStatusTelejiggashaListRowDao
            {
                MessagingStatusTelejiggashaId = row.Table.Columns.Contains("MessagingStatusTelejiggashaId") ? Convert.ToInt32(row["MessagingStatusTelejiggashaId"]) : 0,
                ProgramName = row.Table.Columns.Contains("ProgramName") ? Convert.ToString(row["ProgramName"]) ?? string.Empty : string.Empty,
                TypeOfSMSName = row.Table.Columns.Contains("TypeOfSMSName") ? Convert.ToString(row["TypeOfSMSName"]) ?? string.Empty : string.Empty,
                ContentOfSMS = row.Table.Columns.Contains("ContentOfSMS") ? Convert.ToString(row["ContentOfSMS"]) ?? string.Empty : string.Empty,
                MonthName = row.Table.Columns.Contains("MonthName") ? Convert.ToString(row["MonthName"]) ?? string.Empty : string.Empty,
                Year = row.Table.Columns.Contains("Year") && row["Year"] != DBNull.Value ? Convert.ToInt32(row["Year"]) : null,
                MessageCount = row.Table.Columns.Contains("MessageCount") && row["MessageCount"] != DBNull.Value ? Convert.ToInt32(row["MessageCount"]) : null
            };
        }
    }
}
