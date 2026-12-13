using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.GMPMonthlySummaryUpload;

namespace EPROGRAM.DAL.Repositories.GMPMonthlySummaryUpload
{
    public class GMPMonthlySummaryUploadRepository
    {
        public (List<GMPMonthlySummaryListRowDao> Rows, int Total) GetList()
        {
            var list = new List<GMPMonthlySummaryListRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GMPMonthlySummary_List", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return (list, 0);

                foreach (DataRow row in dt.Rows)
                    list.Add(MapListRow(row));

                return (list, list.Count);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool SaveExcelUpload(List<GMPMonthlySummarySaveRowDao> rows, int? userId, out int savedCount)
        {
            savedCount = 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@Rows", SqlDbType.Structured)
                    {
                        TypeName = "dbo.GMPMonthlySummaryUploadType",
                        Value = BuildUploadTable(rows)
                    },
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@SavedCount", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool ok = db.SaveData("sp_GMPMonthlySummary_Upsert", param);
                db.SqlConnectionClose();

                if (param[2].Value != DBNull.Value)
                    savedCount = Convert.ToInt32(param[2].Value);

                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static DataTable BuildUploadTable(List<GMPMonthlySummarySaveRowDao> rows)
        {
            var table = new DataTable();
            table.Columns.Add("ReportYear", typeof(int));
            table.Columns.Add("MonthName", typeof(string));
            table.Columns.Add("TotalGMPServices", typeof(int));
            table.Columns.Add("TotalMalnourished", typeof(int));

            foreach (var row in rows)
            {
                var dr = table.NewRow();
                dr["ReportYear"] = row.ReportYear.HasValue ? row.ReportYear.Value : DBNull.Value;
                dr["MonthName"] = row.MonthName;
                dr["TotalGMPServices"] = row.TotalGMPServices.HasValue ? row.TotalGMPServices.Value : DBNull.Value;
                dr["TotalMalnourished"] = row.TotalMalnourished.HasValue ? row.TotalMalnourished.Value : DBNull.Value;
                table.Rows.Add(dr);
            }

            return table;
        }

        private static GMPMonthlySummaryListRowDao MapListRow(DataRow row)
        {
            return new GMPMonthlySummaryListRowDao
            {
                GMPMonthlySummaryId = GetInt(row, "GMPMonthlySummaryId"),
                ReportYear = GetInt(row, "ReportYear"),
                MonthName = GetString(row, "MonthName"),
                TotalGMPServices = GetNullableInt(row, "TotalGMPServices"),
                TotalMalnourished = GetNullableInt(row, "TotalMalnourished"),
                IsActive = GetBool(row, "IsActive"),
                CreatedDate = GetNullableDate(row, "CreatedDate"),
                UpdatedDate = GetNullableDate(row, "UpdatedDate")
            };
        }

        private static int GetInt(DataRow row, params string[] columns)
        {
            foreach (var column in columns)
            {
                if (row.Table.Columns.Contains(column) && row[column] != DBNull.Value)
                    return Convert.ToInt32(row[column]);
            }

            return 0;
        }

        private static int? GetNullableInt(DataRow row, params string[] columns)
        {
            foreach (var column in columns)
            {
                if (row.Table.Columns.Contains(column) && row[column] != DBNull.Value)
                    return Convert.ToInt32(row[column]);
            }

            return null;
        }

        private static string GetString(DataRow row, params string[] columns)
        {
            foreach (var column in columns)
            {
                if (row.Table.Columns.Contains(column) && row[column] != DBNull.Value)
                    return Convert.ToString(row[column]) ?? string.Empty;
            }

            return string.Empty;
        }

        private static bool GetBool(DataRow row, params string[] columns)
        {
            foreach (var column in columns)
            {
                if (row.Table.Columns.Contains(column) && row[column] != DBNull.Value)
                    return Convert.ToBoolean(row[column]);
            }

            return false;
        }

        private static DateTime? GetNullableDate(DataRow row, params string[] columns)
        {
            foreach (var column in columns)
            {
                if (row.Table.Columns.Contains(column) && row[column] != DBNull.Value)
                    return Convert.ToDateTime(row[column]);
            }

            return null;
        }
    }
}
