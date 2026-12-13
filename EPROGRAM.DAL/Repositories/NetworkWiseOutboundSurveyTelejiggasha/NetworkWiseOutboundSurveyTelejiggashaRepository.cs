using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.NetworkWiseOutboundSurveyTelejiggasha;

namespace EPROGRAM.DAL.Repositories.NetworkWiseOutboundSurveyTelejiggasha
{
    public class NetworkWiseOutboundSurveyTelejiggashaRepository
    {
        public (List<NetworkWiseOutboundSurveyTelejiggashaListRowDao> Rows, int Total) GetList()
        {
            var list = new List<NetworkWiseOutboundSurveyTelejiggashaListRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_NetworkWiseOutboundSurveyTelejiggasha_GetList", new List<SqlParameter>());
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

        public bool SaveExcelUpload(List<NetworkWiseOutboundSurveyTelejiggashaUploadRowDao> rows, int currentUserId, out int insertedCount)
        {
            insertedCount = 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var table = BuildUploadTable(rows);
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@Rows", SqlDbType.Structured) { TypeName = "dbo.NetworkWiseOutboundSurveyTelejiggashaUploadType", Value = table },
                    new SqlParameter("@EntryBy", currentUserId),
                    new SqlParameter("@InsertedCount", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool ok = db.SaveData("sp_NetworkWiseOutboundSurveyTelejiggasha_ExcelUpload_Save", param);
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

        private DataTable BuildUploadTable(List<NetworkWiseOutboundSurveyTelejiggashaUploadRowDao> rows)
        {
            var table = new DataTable();
            table.Columns.Add("ProgramName", typeof(string));
            table.Columns.Add("SampleSize", typeof(string));
            table.Columns.Add("ObjectiveOfSurvey", typeof(string));
            table.Columns.Add("Findings", typeof(string));
            table.Columns.Add("MonthName", typeof(string));
            table.Columns.Add("Year", typeof(string));

            foreach (var row in rows)
            {
                var dr = table.NewRow();
                dr["ProgramName"] = ToDbNullableString(row.ProgramName);
                dr["SampleSize"] = ToDbNullableString(row.SampleSize);
                dr["ObjectiveOfSurvey"] = ToDbNullableString(row.ObjectiveOfSurvey);
                dr["Findings"] = ToDbNullableString(row.Findings);
                dr["MonthName"] = ToDbNullableString(row.MonthName);
                dr["Year"] = ToDbNullableString(row.Year);
                table.Rows.Add(dr);
            }

            return table;
        }

        private static object ToDbNullableString(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
        }

        public List<string> GetNetworkLookup()
        {
            var list = new List<string>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_MessagingStatusTelejiggasha_ProgramShortName_DDL", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        var network = row.Table.Columns.Contains("ProgramShortName") && row["ProgramShortName"] != DBNull.Value
                            ? Convert.ToString(row["ProgramShortName"])?.Trim()
                            : string.Empty;
                        
                        if (!string.IsNullOrWhiteSpace(network))
                            list.Add(network);
                    }
                }
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
            finally
            {
                db.SqlConnectionClose();
            }

            return list;
        }

        public List<string> GetMonthLookup()
        {
            var list = new List<string>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_MessagingStatusTelejiggasha_Month_DDL", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        var month = row.Table.Columns.Contains("MonthName") && row["MonthName"] != DBNull.Value
                            ? Convert.ToString(row["MonthName"])?.Trim()
                            : string.Empty;
                        
                        if (!string.IsNullOrWhiteSpace(month))
                            list.Add(month);
                    }
                }
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
            finally
            {
                db.SqlConnectionClose();
            }

            return list;
        }

        public List<string> GetYearLookup()
        {
            var list = new List<string>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_MessagingStatusTelejiggasha_Year_DDL", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        var year = row.Table.Columns.Contains("Year") && row["Year"] != DBNull.Value
                            ? Convert.ToString(row["Year"])?.Trim()
                            : string.Empty;
                        
                        if (!string.IsNullOrWhiteSpace(year))
                            list.Add(year);
                    }
                }
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
            finally
            {
                db.SqlConnectionClose();
            }

            return list;
        }

        public bool Update(NetworkWiseOutboundSurveyTelejiggashaListRowDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@NetworkWiseOutboundSurveyId", model.NetworkWiseOutboundSurveyId),
                    new SqlParameter("@ProgramName", (object?)model.ProgramName ?? DBNull.Value),
                    new SqlParameter("@SampleSize", (object?)model.SampleSize ?? DBNull.Value),
                    new SqlParameter("@ObjectiveOfSurvey", (object?)model.ObjectiveOfSurvey ?? DBNull.Value),
                    new SqlParameter("@Findings", (object?)model.Findings ?? DBNull.Value),
                    new SqlParameter("@MonthName", (object?)model.MonthName ?? DBNull.Value),
                    new SqlParameter("@Year", (object?)model.Year ?? DBNull.Value),
                    new SqlParameter("@UpdatedBy", currentUserId)
                };

                bool ok = db.SaveData("sp_NetworkWiseOutboundSurveyTelejiggasha_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static NetworkWiseOutboundSurveyTelejiggashaListRowDao MapRow(DataRow row)
        {
            return new NetworkWiseOutboundSurveyTelejiggashaListRowDao
            {
                NetworkWiseOutboundSurveyId = row.Table.Columns.Contains("NetworkWiseOutboundSurveyId") && row["NetworkWiseOutboundSurveyId"] != DBNull.Value
                    ? Convert.ToInt32(row["NetworkWiseOutboundSurveyId"])
                    : 0,
                ProgramName = row.Table.Columns.Contains("ProgramName") ? Convert.ToString(row["ProgramName"]) ?? string.Empty : string.Empty,
                SampleSize = row.Table.Columns.Contains("SampleSize") && row["SampleSize"] != DBNull.Value
                    ? Convert.ToInt32(row["SampleSize"])
                    : null,
                ObjectiveOfSurvey = row.Table.Columns.Contains("ObjectiveOfSurvey") ? Convert.ToString(row["ObjectiveOfSurvey"]) ?? string.Empty : string.Empty,
                Findings = row.Table.Columns.Contains("Findings") ? Convert.ToString(row["Findings"]) ?? string.Empty : string.Empty,
                MonthName = row.Table.Columns.Contains("MonthName") ? Convert.ToString(row["MonthName"]) ?? string.Empty : string.Empty,
                Year = row.Table.Columns.Contains("Year") && row["Year"] != DBNull.Value
                    ? Convert.ToInt32(row["Year"])
                    : null
            };
        }
    }
}



