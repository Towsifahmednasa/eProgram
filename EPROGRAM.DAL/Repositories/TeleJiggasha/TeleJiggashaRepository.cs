using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.TeleJiggasha;

namespace EPROGRAM.DAL.Repositories.TeleJiggasha
{
    public class TeleJiggashaRepository
    {
        public (List<TeleJiggashaListRowDao> Rows, int Total) GetList()
        {
            var list = new List<TeleJiggashaListRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_TeleJiggasha_GetList", new List<SqlParameter>());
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

        public List<string> GetGenderLookup()
        {
            return GetSingleColumnList("SELECT GenderName FROM dbo.Tbl_Gender WHERE GenderName IS NOT NULL AND LTRIM(RTRIM(GenderName)) <> '' ORDER BY GenderName", "GenderName");
        }

        public List<string> GetMaritalStatusLookup()
        {
            return GetSingleColumnList("SELECT MaritalStatus FROM dbo.Tbl_MaritalStatus WHERE MaritalStatus IS NOT NULL AND LTRIM(RTRIM(MaritalStatus)) <> '' ORDER BY MaritalStatus", "MaritalStatus");
        }

        public bool SaveExcelUpload(List<TeleJiggashaUploadRowDao> rows, int currentUserId, out int insertedCount)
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
                        TypeName = "dbo.TeleJiggashaUploadType",
                        Value = table
                    },
                    new SqlParameter("@EntryBy", currentUserId),
                    new SqlParameter("@InsertedCount", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool ok = db.SaveData("sp_TeleJiggasha_ExcelUpload_Save", param);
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

        private List<string> GetSingleColumnList(string sql, string columnName)
        {
            var list = new List<string>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTableByQuery(sql, new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    var value = row[columnName]?.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                        list.Add(value.Trim());
                }

                return list.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private DataTable BuildUploadTable(List<TeleJiggashaUploadRowDao> rows)
        {
            var table = new DataTable();
            table.Columns.Add("CallDate", typeof(DateTime));
            table.Columns.Add("CallStatus", typeof(string));
            table.Columns.Add("CellNo", typeof(string));
            table.Columns.Add("CounselorName", typeof(string));
            table.Columns.Add("CounselorGender", typeof(string));
            table.Columns.Add("CounselingArea", typeof(string));
            table.Columns.Add("CallerName", typeof(string));
            table.Columns.Add("CallerAgeGroup", typeof(string));
            table.Columns.Add("CallerAge", typeof(int));
            table.Columns.Add("CallerSex", typeof(string));
            table.Columns.Add("MaritalStatus", typeof(string));
            table.Columns.Add("DivisionName", typeof(string));
            table.Columns.Add("DistrictName", typeof(string));
            table.Columns.Add("ThanaName", typeof(string));
            table.Columns.Add("AcademicQualification", typeof(string));
            table.Columns.Add("SourceOfShortCode", typeof(string));
            table.Columns.Add("NumberOfChildren", typeof(int));
            table.Columns.Add("Occupation", typeof(string));
            table.Columns.Add("MainQuestionAsked", typeof(string));

            foreach (var row in rows)
            {
                var dr = table.NewRow();
                dr["CallDate"] = row.Date.HasValue ? row.Date.Value : DBNull.Value;
                dr["CallStatus"] = "Inbound";
                dr["CellNo"] = ToDbNullableString(row.MobileNo);
                dr["CounselorName"] = ToDbNullableString(row.CounselorName);
                dr["CounselorGender"] = ToDbNullableString(row.CounselorGender);
                dr["CounselingArea"] = ToDbNullableString(row.CounselingArea);
                dr["CallerName"] = ToDbNullableString(row.CallerName);
                dr["CallerAgeGroup"] = ToDbNullableString(row.CallerAgeGroup);
                dr["CallerAge"] = ToDbNullableInt(row.CallerAge);
                dr["CallerSex"] = ToDbNullableString(row.CallerSex);
                dr["MaritalStatus"] = ToDbNullableString(row.MaritalStatus);
                dr["DivisionName"] = ToDbNullableString(row.DivisionName);
                dr["DistrictName"] = ToDbNullableString(row.DistrictName);
                dr["ThanaName"] = ToDbNullableString(row.ThanaName);
                dr["AcademicQualification"] = ToDbNullableString(row.AcademicQualification);
                dr["SourceOfShortCode"] = ToDbNullableString(row.SourceOfShortCode);
                dr["NumberOfChildren"] = ToDbNullableInt(row.NumberOfChild);
                dr["Occupation"] = ToDbNullableString(row.Occupation);
                dr["MainQuestionAsked"] = ToDbNullableString(row.MainQuestionAsked);
                table.Rows.Add(dr);
            }

            return table;
        }

        private static object ToDbNullableString(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
        }

        private static object ToDbNullableInt(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return DBNull.Value;

            return int.TryParse(value.Trim(), out var parsed) ? parsed : DBNull.Value;
        }

        private TeleJiggashaListRowDao MapRow(DataRow row)
        {
            return new TeleJiggashaListRowDao
            {
                TeleJiggashaId = row.Table.Columns.Contains("TeliJiggashaMasterId") ? row.Field<int>("TeliJiggashaMasterId") : 0,
                Date = row.Table.Columns.Contains("CallDate") ? row.Field<DateTime?>("CallDate") : null,
                CallStatus = row.Table.Columns.Contains("CallStatus") ? (row.Field<string>("CallStatus") ?? string.Empty) : string.Empty,
                MobileNo = row.Table.Columns.Contains("CellNo") ? (row.Field<string>("CellNo") ?? string.Empty) : string.Empty,
                CounselorName = row.Table.Columns.Contains("CounselorName") ? (row.Field<string>("CounselorName") ?? string.Empty) : string.Empty,
                CounselorGender = row.Table.Columns.Contains("CounselorGender") ? (row.Field<string>("CounselorGender") ?? string.Empty) : string.Empty,
                CounselingArea = row.Table.Columns.Contains("CounselingArea") ? (row.Field<string>("CounselingArea") ?? string.Empty) : string.Empty,
                CallerName = row.Table.Columns.Contains("CallerName") ? (row.Field<string>("CallerName") ?? string.Empty) : string.Empty,
                CallerAgeGroup = row.Table.Columns.Contains("CallerAgeGroup") ? (row.Field<string>("CallerAgeGroup") ?? string.Empty) : string.Empty,
                CallerAge = row.Table.Columns.Contains("CallerAge") ? Convert.ToString(row["CallerAge"]) ?? string.Empty : string.Empty,
                CallerSex = row.Table.Columns.Contains("CallerSex") ? (row.Field<string>("CallerSex") ?? string.Empty) : string.Empty,
                MaritalStatus = row.Table.Columns.Contains("MaritalStatus") ? (row.Field<string>("MaritalStatus") ?? string.Empty) : string.Empty,
                DivisionName = row.Table.Columns.Contains("DivisionName") ? (row.Field<string>("DivisionName") ?? string.Empty) : string.Empty,
                DistrictName = row.Table.Columns.Contains("DistrictName") ? (row.Field<string>("DistrictName") ?? string.Empty) : string.Empty,
                ThanaName = row.Table.Columns.Contains("ThanaName") ? (row.Field<string>("ThanaName") ?? string.Empty) : string.Empty,
                AcademicQualification = row.Table.Columns.Contains("AcademicQualification") ? (row.Field<string>("AcademicQualification") ?? string.Empty) : string.Empty,
                SourceOfShortCode = row.Table.Columns.Contains("SourceOfShortCode") ? (row.Field<string>("SourceOfShortCode") ?? string.Empty) : string.Empty,
                NumberOfChild = row.Table.Columns.Contains("NumberOfChildren") ? Convert.ToString(row["NumberOfChildren"]) ?? string.Empty : string.Empty,
                Occupation = row.Table.Columns.Contains("Occupation") ? (row.Field<string>("Occupation") ?? string.Empty) : string.Empty,
                MainQuestionAsked = row.Table.Columns.Contains("MainQuestionAsked") ? (row.Field<string>("MainQuestionAsked") ?? string.Empty) : string.Empty,
                IsActive = true
            };
        }
    }
}
