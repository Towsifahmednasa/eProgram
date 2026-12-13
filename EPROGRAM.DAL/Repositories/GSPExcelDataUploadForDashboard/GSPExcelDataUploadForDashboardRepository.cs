using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Interfaces.GSPExcelDataUploadForDashboard;
using EPROGRAM.DAO.Entities.GSPExcelDataUploadForDashboard;

namespace EPROGRAM.DAL.Repositories.GSPExcelDataUploadForDashboard
{
    public class GSPExcelDataUploadForDashboardRepository : IGSPExcelDataUploadForDashboardRepository
    {
        public (List<GSPExcelDataUploadForDashboardListRowDao> Rows, int Total) GetList()
        {
            var list = new List<GSPExcelDataUploadForDashboardListRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GSPExcelDataUploadForDashboard_List", new List<SqlParameter>());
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

        public bool SaveExcelUpload(List<GSPExcelDataUploadForDashboardSaveRowDao> rows, int? entryBy, out int insertedCount)
        {
            insertedCount = 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@Rows", SqlDbType.Structured)
                    {
                        TypeName = "dbo.GSPExcelDataUploadForDashboardUploadType",
                        Value = BuildUploadTable(rows)
                    },
                    new SqlParameter("@EntryBy", (object?)entryBy ?? DBNull.Value),
                    new SqlParameter("@InsertedCount", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool ok = db.SaveData("sp_GSPExcelDataUploadForDashboard_Insert", param);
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

        private static DataTable BuildUploadTable(List<GSPExcelDataUploadForDashboardSaveRowDao> rows)
        {
            var table = new DataTable();
            table.Columns.Add("Project", typeof(string));
            table.Columns.Add("ReportingMonth", typeof(DateTime));
            table.Columns.Add("TotalProvider", typeof(decimal));
            table.Columns.Add("Tuberculosis", typeof(decimal));
            table.Columns.Add("Pregnancy", typeof(decimal));
            table.Columns.Add("GMP", typeof(decimal));
            table.Columns.Add("LAPMReferred", typeof(decimal));

            foreach (var row in rows)
            {
                var dr = table.NewRow();
                dr["Project"] = string.IsNullOrWhiteSpace(row.Project) ? DBNull.Value : row.Project.Trim();
                dr["ReportingMonth"] = row.ReportingMonth.HasValue ? row.ReportingMonth.Value : DBNull.Value;
                dr["TotalProvider"] = row.TotalProvider.HasValue ? row.TotalProvider.Value : DBNull.Value;
                dr["Tuberculosis"] = row.Tuberculosis.HasValue ? row.Tuberculosis.Value : DBNull.Value;
                dr["Pregnancy"] = row.Pregnancy.HasValue ? row.Pregnancy.Value : DBNull.Value;
                dr["GMP"] = row.GMP.HasValue ? row.GMP.Value : DBNull.Value;
                dr["LAPMReferred"] = row.LAPMReferred.HasValue ? row.LAPMReferred.Value : DBNull.Value;
                table.Rows.Add(dr);
            }

            return table;
        }

        private static GSPExcelDataUploadForDashboardListRowDao MapListRow(DataRow row)
        {
            return new GSPExcelDataUploadForDashboardListRowDao
            {
                GSPExcelDataUploadForDashboardId = GetInt(row, "GSPExcelDataUploadForDashboardId", "UploadId"),
                ProjectName = GetString(row, "ProjectName", "Project"),
                ReportingMonth = GetNullableDate(row, "ReportingMonth"),
                TotalProvider = GetNullableDecimal(row, "TotalProvider"),
                Tuberculosis = GetNullableDecimal(row, "Tuberculosis"),
                Pregnancy = GetNullableDecimal(row, "Pregnancy"),
                GMP = GetNullableDecimal(row, "GMP"),
                LAPMReferred = GetNullableDecimal(row, "LAPMReferred"),
                EntryDate = GetNullableDate(row, "EntryDate")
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

        private static string GetString(DataRow row, params string[] columns)
        {
            foreach (var column in columns)
            {
                if (row.Table.Columns.Contains(column) && row[column] != DBNull.Value)
                    return Convert.ToString(row[column]) ?? string.Empty;
            }

            return string.Empty;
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

        private static decimal? GetNullableDecimal(DataRow row, params string[] columns)
        {
            foreach (var column in columns)
            {
                if (row.Table.Columns.Contains(column) && row[column] != DBNull.Value)
                    return Convert.ToDecimal(row[column]);
            }

            return null;
        }
    }
}
