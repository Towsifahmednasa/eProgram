using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    public class DonorRepository
    {
        public List<DonorDao> GetAll(bool onlyActive)
        {
            var list = new List<DonorDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@OnlyActive", onlyActive)
                };

                DataTable? dt = db.GetDataTable("sp_PM_Donor_GetAll", param);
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

        public List<DonorDao> GetDropdown()
        {
            var list = new List<DonorDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_PM_Donor_DDL");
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

        public DonorDao? GetById(int donorId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DonorId", donorId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_Donor_GetById", param);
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

        public int Insert(DonorDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DonorCode", (object?)entity.DonorCode ?? DBNull.Value),
                    new SqlParameter("@DonorName", entity.DonorName),
                    new SqlParameter("@DonorType", entity.DonorType),
                    new SqlParameter("@DonorContactPerson", entity.DonorContactPerson),
                    new SqlParameter("@ContactNumber", entity.ContactNumber),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
                };

                int newId = db.SaveDataReturnPrimaryKey("sp_PM_Donor_Insert", param);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(DonorDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DonorId", entity.DonorId),
                    new SqlParameter("@DonorCode", (object?)entity.DonorCode ?? DBNull.Value),
                    new SqlParameter("@DonorName", entity.DonorName),
                    new SqlParameter("@DonorType", entity.DonorType),
                    new SqlParameter("@DonorContactPerson", entity.DonorContactPerson),
                    new SqlParameter("@ContactNumber", entity.ContactNumber),
                    new SqlParameter("@IsActive", entity.IsActive),
                    new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_PM_Donor_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool SoftDelete(int donorId, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DonorId", donorId),
                    new SqlParameter("@UpdateBy", userId)
                };

                bool ok = db.UpdateData("sp_PM_Donor_SoftDelete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsNameExists(string donorName, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DonorName", (object?)donorName ?? DBNull.Value),
                    new SqlParameter("@ExcludeId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_Donor_IsNameExists", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;

                int count = Convert.ToInt32(dt.Rows[0]["ExistsCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsCodeExists(string donorCode, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DonorCode", (object?)donorCode ?? DBNull.Value),
                    new SqlParameter("@ExcludeId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_Donor_IsCodeExists", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;

                int count = Convert.ToInt32(dt.Rows[0]["ExistsCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private DonorDao MapDropdownRow(DataRow row)
        {
            return new DonorDao
            {
                DonorId = row.Field<int>("DonorId"),
                DonorName = row.Field<string>("DonorName") ?? string.Empty
            };
        }

        private DonorDao MapRow(DataRow row)
        {
            return new DonorDao
            {
                DonorId = row.Field<int>("DonorId"),
                DonorCode = row.Field<string>("DonorCode") ?? string.Empty,
                DonorName = row.Field<string>("DonorName") ?? string.Empty,
                DonorType = row.Field<string>("DonorType") ?? "L",
                DonorContactPerson = row.Field<string>("DonorContactPerson") ?? string.Empty,
                ContactNumber = row.Field<string>("ContactNumber") ?? string.Empty,
                IsActive = row.Field<bool>("IsActive"),
                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDate = row.Field<DateTime>("EntryDate"),
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate") ? row.Field<DateTime?>("UpdateDate") : null
            };
        }
    }
}
