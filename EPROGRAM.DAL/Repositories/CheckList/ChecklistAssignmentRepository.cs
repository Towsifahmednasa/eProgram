using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.CheckList;

namespace EPROGRAM.DAL.Repositories.CheckList
{
    public class ChecklistAssignmentRepository
    {
        // 1) GetAll for grid
        public List<ChecklistAssignmentRowDao> GetAll()
        {
            var list = new List<ChecklistAssignmentRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                // IMPORTANT: pass empty parameter list, not null
                var param = new List<SqlParameter>();

                DataTable? dt = db.GetDataTable(
                    "sp_CheckList_Assignment_GetAll",
                    param
                );
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapRow(row));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // 2) Save all mappings (full replace)
        public bool SaveAll(List<ChecklistAssignmentMapDao> mappings, int userId)
        {
            mappings ??= new List<ChecklistAssignmentMapDao>();

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                string xml = BuildXml(mappings);

                var param = new List<SqlParameter>
                {
                    new SqlParameter("@MappingXml", (object)xml ?? DBNull.Value),
                    new SqlParameter("@UserId", userId)
                };

                bool ok = db.UpdateData("sp_CheckList_Assignment_SaveAll", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool UpdateForSet(int setId, List<int> programIds, bool isActive, int userId)
        {
            programIds ??= new List<int>();

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                string xml = BuildProgramIdsXml(programIds);

                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", setId),
                    new SqlParameter("@ProgramIdsXml", (object)xml ?? DBNull.Value),
                    new SqlParameter("@IsActive", isActive),
                    new SqlParameter("@UserId", userId)
                };

                bool ok = db.UpdateData("sp_CheckList_Assignment_UpdateForSet", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private ChecklistAssignmentRowDao MapRow(DataRow row)
        {
            return new ChecklistAssignmentRowDao
            {
                AssignmentId = GetIntIfExists(row, "AssignmentId"),
                SetId = row.Field<int>("SetId"),
                SetCode = row.Field<string>("SetCode") ?? string.Empty,
                SetName = row.Field<string>("SetName") ?? string.Empty,
                VersionNo = row.Field<int>("VersionNo"),
                SetIsActive = row.Field<bool>("SetIsActive"),
                IsActive = row.Table.Columns.Contains("IsActive") && !row.IsNull("IsActive")
                    ? Convert.ToBoolean(row["IsActive"])
                    : true,
                ProgramNames = GetStringIfExists(row, "ProgramNames"),
                ProgramIdsCsv = GetStringIfExists(row, "ProgramIds")
            };
        }

        private string BuildXml(List<ChecklistAssignmentMapDao> mappings)
        {
            var sb = new StringBuilder();
            sb.Append("<Rows>");

            foreach (var m in mappings)
            {
                if (m.SetId <= 0 || m.ProgramId <= 0) continue;

                sb.Append("<R")
                  .Append(" SetId='").Append(m.SetId).Append('\'')
                  .Append(" ProgramId='").Append(m.ProgramId).Append('\'')
                  .Append(" IsActive='").Append(m.IsActive ? "1" : "0").Append('\'')
                  .Append(" />");
            }

            sb.Append("</Rows>");
            return sb.ToString();
        }

        private string BuildProgramIdsXml(List<int> programIds)
        {
            var sb = new StringBuilder();
            sb.Append("<Rows>");

            foreach (var id in programIds)
            {
                if (id <= 0) continue;

                sb.Append("<R")
                  .Append(" ProgramId='").Append(id).Append('\'')
                  .Append(" />");
            }

            sb.Append("</Rows>");
            return sb.ToString();
        }

        public ChecklistAssignmentEditDao? GetEditDataBySetId(int setId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", setId)
                };

                DataTable? dt = db.GetDataTable(
                    "sp_CheckList_Assignment_GetBySetId",
                    param
                );
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;

                var programIds = new List<int>();
                int resultSetId = 0;
                bool isActive = true;

                foreach (DataRow row in dt.Rows)
                {
                    if (resultSetId <= 0)
                    {
                        resultSetId = GetIntIfExists(row, "SetId");
                        if (row.Table.Columns.Contains("IsActive") && !row.IsNull("IsActive"))
                        {
                            isActive = Convert.ToBoolean(row["IsActive"]);
                        }
                    }

                    int programId = GetIntIfExists(row, "ProgramId");
                    if (programId > 0)
                    {
                        programIds.Add(programId);
                    }
                }

                return new ChecklistAssignmentEditDao
                {
                    SetId = resultSetId,
                    ProgramIds = programIds.Distinct().ToList(),
                    IsActive = isActive
                };
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ChecklistAssignmentProgramDao> GetProgramsBySetId(int setId)
        {
            var list = new List<ChecklistAssignmentProgramDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", setId)
                };

                DataTable? dt = db.GetDataTable(
                    "sp_CheckList_Assignment_GetProgramsBySetId",
                    param
                );
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ChecklistAssignmentProgramDao
                    {
                        ProgramId = GetIntIfExists(row, "ProgramId"),
                        ProgramName = GetStringIfExists(row, "ProgramName"),
                        ProgramShortName = GetStringIfExists(row, "ProgramShortName"),
                        ProgramCode = GetStringIfExists(row, "ProgramCode"),
                        IsActive = row.Table.Columns.Contains("IsActive") && !row.IsNull("IsActive")
                            ? row.Field<bool>("IsActive")
                            : true
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool DeleteBySetProgram(int setId, int programId, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@SetId", setId),
                    new SqlParameter("@ProgramId", programId),
                    new SqlParameter("@UserId", userId)
                };

                bool ok = db.UpdateData(
                    "sp_CheckList_Assignment_DeleteBySetProgram",
                    param
                );
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static int GetIntIfExists(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName)) return 0;
            if (row.IsNull(columnName)) return 0;
            return Convert.ToInt32(row[columnName]);
        }

        private static string GetStringIfExists(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName)) return string.Empty;
            if (row.IsNull(columnName)) return string.Empty;
            return row.Field<string>(columnName) ?? string.Empty;
        }
    }
}
