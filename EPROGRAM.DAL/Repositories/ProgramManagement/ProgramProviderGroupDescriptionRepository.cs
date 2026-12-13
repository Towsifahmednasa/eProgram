using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    /// <summary>
    /// Mapping repository: Project ↔ ProviderGroupDescription
    /// Backed by tbl_PM_ProgramProviderGroupDescription.
    /// </summary>
    public class ProgramProviderGroupDescriptionRepository
    {
        // ----------------------------------------------------
        // Get all ProviderGroupDescriptionId for a Project
        // ----------------------------------------------------
        public List<int> GetIdsByProject(int projectId)
        {
            var list = new List<int>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProjectId", projectId)
                };

                DataTable? dt =
                    db.GetDataTable("sp_PM_ProgramProviderGroupDescription_GetByProject", param);

                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(row.Field<int>("ProviderGroupDescriptionId"));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        // ----------------------------------------------------
        // Delete all mappings for a Project
        // ----------------------------------------------------
        public void DeleteByProject(int projectId)
        {
            var db = new DataAccessManager();

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProjectId", projectId)
                };

                db.DeleteData("sp_PM_ProgramProviderGroupDescription_DeleteByProject", param);

            }
            catch
            {
                throw;
            }
        }

        public void DeleteByProject(int projectId, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProjectId", projectId)
            };

            db.DeleteData("sp_PM_ProgramProviderGroupDescription_DeleteByProject", param);
        }

        // ----------------------------------------------------
        // Insert new mapping row
        // ----------------------------------------------------
        public void Insert(int projectId, int providerGroupDescriptionId, int? entryBy)
        {
            var db = new DataAccessManager();

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProjectId", projectId),
                    new SqlParameter("@ProviderGroupDescriptionId", providerGroupDescriptionId),
                    new SqlParameter("@IsActive", 1),
                    new SqlParameter("@EntryBy", (object?)entryBy ?? DBNull.Value)
                };

                db.SaveData("sp_PM_ProgramProviderGroupDescription_Insert", param);
            }
            catch
            {
                throw;
            }
        }

        public void Insert(int projectId, int providerGroupDescriptionId, int? entryBy, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProjectId", projectId),
                new SqlParameter("@ProviderGroupDescriptionId", providerGroupDescriptionId),
                new SqlParameter("@IsActive", 1),
                new SqlParameter("@EntryBy", (object?)entryBy ?? DBNull.Value)
            };

            db.SaveData("sp_PM_ProgramProviderGroupDescription_Insert", param);
        }
    }
}
