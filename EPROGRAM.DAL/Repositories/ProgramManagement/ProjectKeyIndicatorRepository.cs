using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    public class ProjectKeyIndicatorRepository
    {
        public List<ProjectKeyIndicatorDao> GetAll(bool onlyActive)
        {
            var list = new List<ProjectKeyIndicatorDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@OnlyActive", onlyActive)
                };

                DataTable? dt = db.GetDataTable("sp_PM_ProjectKeyIndicator_GetAll", param);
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

        public ProjectKeyIndicatorDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProjectKeyIndicatorId", id)
                };

                DataTable? dt = db.GetDataTable("sp_PM_ProjectKeyIndicator_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                return MapRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int Insert(ProjectKeyIndicatorDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@IndicatorName", entity.IndicatorName),
                    new SqlParameter("@ShortName", entity.ShortName),
                    new SqlParameter("@Remarks", entity.Remarks),
                    new SqlParameter("@IndicatorCode",
                        (object?)entity.IndicatorCode ?? DBNull.Value),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@EntryBy",
                        (object?)entity.EntryBy ?? DBNull.Value)
                };

                int newId = db.SaveDataReturnPrimaryKey(
                    "sp_PM_ProjectKeyIndicator_Insert", param);

                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(ProjectKeyIndicatorDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProjectKeyIndicatorId", entity.ProjectKeyIndicatorId),
                    new SqlParameter("@IndicatorName", entity.IndicatorName),
                    new SqlParameter("@ShortName", entity.ShortName),
                    new SqlParameter("@Remarks", entity.Remarks),
                    new SqlParameter("@IndicatorCode",
                        (object?)entity.IndicatorCode ?? DBNull.Value),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UpdateBy",
                        (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_PM_ProjectKeyIndicator_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsNameExists(string name, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@IndicatorName",
                        (object?)name ?? DBNull.Value),
                    new SqlParameter("@ExcludeId", excludeId)
                };

                DataTable? dt =
                    db.GetDataTable("sp_PM_ProjectKeyIndicator_IsNameExists", param);

                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return false;

                int count = Convert.ToInt32(dt.Rows[0]["ExistsCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ProjectKeyIndicatorDao> GetDropdown()
        {
            var list = new List<ProjectKeyIndicatorDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_PM_ProjectKeyIndicator_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                    list.Add(MapDropdownRow(row));

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool HasActiveProgram(int projectKeyIndicatorId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProjectKeyIndicatorId", projectKeyIndicatorId)
                };

                DataTable? dt =
                    db.GetDataTable("sp_PM_ProjectKeyIndicator_HasActiveProgram", param);

                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return false;

                int count = Convert.ToInt32(dt.Rows[0]["ExistsCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private ProjectKeyIndicatorDao MapDropdownRow(DataRow row)
        {
            return new ProjectKeyIndicatorDao
            {
                ProjectKeyIndicatorId = row.Field<int>("ProjectKeyIndicatorId"),
                IndicatorName = row.Field<string>("IndicatorName") ?? string.Empty
            };
        }

        private ProjectKeyIndicatorDao MapRow(DataRow row)
        {
            return new ProjectKeyIndicatorDao
            {
                ProjectKeyIndicatorId = row.Field<int>("ProjectKeyIndicatorId"),
                IndicatorName = row.Field<string>("IndicatorName") ?? string.Empty,
                ShortName = row.Field<string>("ShortName") ?? string.Empty,
                Remarks = row.Field<string>("Remarks") ?? string.Empty,
                IndicatorCode = row.Field<string?>("IndicatorCode"),
                IsActive = row.Field<bool>("IsActive"),
                EntryBy = row.Table.Columns.Contains("EntryBy")
                    ? row.Field<int?>("EntryBy")
                    : null,
                EntryDate = row.Field<DateTime>("EntryDate"),
                UpdateBy = row.Table.Columns.Contains("UpdateBy")
                    ? row.Field<int?>("UpdateBy")
                    : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate")
                    ? row.Field<DateTime?>("UpdateDate")
                    : null,
                HasProgram = row.Table.Columns.Contains("HasProgram") ? Convert.ToBoolean(row["HasProgram"]) : false,
                HasActiveProgram = row.Table.Columns.Contains("HasActiveProgram") ? Convert.ToBoolean(row["HasActiveProgram"]) : false
            };
        }
    }
}
