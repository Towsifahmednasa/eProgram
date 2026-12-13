using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    public class ProfessionalQualificationRepository
    {
        public List<ProfessionalQualificationDao> GetAll(bool onlyActive)
        {
            var list = new List<ProfessionalQualificationDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter> { new SqlParameter("@OnlyActive", onlyActive) };
                DataTable? dt = db.GetDataTable("sp_PM_ProfessionalQualification_GetAll", p);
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

        public ProfessionalQualificationDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter> { new SqlParameter("@QualificationId", id) };
                DataTable? dt = db.GetDataTable("sp_PM_ProfessionalQualification_GetById", p);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;
                return MapRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ProfessionalQualificationDao> GetDropdown()
        {
            var list = new List<ProfessionalQualificationDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_ProfessionalQualification_DDL");
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProfessionalQualificationDao
                    {
                        QualificationId = row.Field<int>("QualificationId"),
                        QualificationName = row.Field<string>("QualificationName") ?? string.Empty,
                        IsActive = true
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

        public int Insert(ProfessionalQualificationDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@QualificationName", entity.QualificationName),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value),
                    new SqlParameter("@NewId", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                db.SaveData("sp_PM_ProfessionalQualification_Insert", p);
                db.SqlConnectionClose();

                return Convert.ToInt32(p[^1].Value);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(ProfessionalQualificationDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@QualificationId", entity.QualificationId),
                    new SqlParameter("@QualificationName", entity.QualificationName),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_PM_ProfessionalQualification_Update", p);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool SoftDelete(int id, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@QualificationId", id),
                    new SqlParameter("@UpdateBy", userId)
                };

                bool ok = db.UpdateData("sp_PM_ProfessionalQualification_SoftDelete", p);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public (bool ok, string mode, string message) DeleteSmart(int id, int performedBy)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@QualificationId", id),
                    new SqlParameter("@PerformedBy", performedBy),
                    new SqlParameter("@ResultCode", SqlDbType.VarChar, 10) { Direction = ParameterDirection.Output },
                    new SqlParameter("@Message", SqlDbType.NVarChar, 300) { Direction = ParameterDirection.Output }
                };

                db.DeleteData("sp_PM_ProfessionalQualification_Delete", p);
                db.SqlConnectionClose();

                string mode = Convert.ToString(p[2].Value) ?? "BLOCK";
                string msg = Convert.ToString(p[3].Value) ?? "Operation failed.";
                bool ok = (mode == "HARD" || mode == "SOFT");
                return (ok, mode, msg);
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
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@QualificationName", name),
                    new SqlParameter("@ExcludeId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_ProfessionalQualification_IsNameExists", p);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                return Convert.ToInt32(dt.Rows[0]["IsExists"]) == 1;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool HasLinkedProviders(int qualificationId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                const string query = @"
                    SELECT COUNT(1) AS LinkedCount
                    FROM dbo.tbl_Provider_Master WITH (NOLOCK)
                    WHERE ProfessionalQualificationId = @QualificationId";

                var p = new List<SqlParameter>
                {
                    new SqlParameter("@QualificationId", qualificationId)
                };

                DataTable? dt = db.GetDataTableByQuery(query, p);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                return Convert.ToInt32(dt.Rows[0]["LinkedCount"]) > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private ProfessionalQualificationDao MapRow(DataRow row)
        {
            return new ProfessionalQualificationDao
            {
                QualificationId = row.Field<int>("QualificationId"),
                QualificationName = row.Field<string>("QualificationName") ?? string.Empty,
                IsActive = row.Field<bool>("IsActive"),
                CreatedAt = row.Table.Columns.Contains("CreatedAt") ? row.Field<DateTime?>("CreatedAt") : null,
                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDate = row.Table.Columns.Contains("EntryDate") ? row.Field<DateTime?>("EntryDate") : null,
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate") ? row.Field<DateTime?>("UpdateDate") : null
            };
        }
    }
}
