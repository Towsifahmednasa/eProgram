using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    public class ProgramProviderGroupRepository
    {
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

                DataTable? dt = db.GetDataTable("sp_PM_ProgramProviderGroup_GetByProject", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
{
    if (row.Table.Columns.Contains("ProviderGroupId"))
    {
        list.Add(row.Field<int>("ProviderGroupId"));
    }
    else if (row.Table.Columns.Contains("ProgramId"))
    {
        list.Add(row.Field<int>("ProgramId"));
    }
}
                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void DeleteByProject(int projectId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter> { new SqlParameter("@ProjectId", projectId) };
                db.DeleteData("sp_PM_ProgramProviderGroup_DeleteByProject", param);
                db.SqlConnectionClose();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void DeleteByProject(int projectId, DataAccessManager db)
        {
            var param = new List<SqlParameter> { new SqlParameter("@ProjectId", projectId) };
            db.DeleteData("sp_PM_ProgramProviderGroup_DeleteByProject", param);
        }

        public void Insert(int projectId, int providerGroupId, int? entryBy)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProjectId", projectId),
                    new SqlParameter("@ProviderGroupId", providerGroupId),
                    new SqlParameter("@IsActive", 1),
                    new SqlParameter("@EntryBy", (object?)entryBy ?? DBNull.Value)
                };

                db.SaveData("sp_PM_ProgramProviderGroup_Insert", param);
                db.SqlConnectionClose();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void Insert(int projectId, int providerGroupId, int? entryBy, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProjectId", projectId),
                new SqlParameter("@ProviderGroupId", providerGroupId),
                new SqlParameter("@IsActive", 1),
                new SqlParameter("@EntryBy", (object?)entryBy ?? DBNull.Value)
            };

            db.SaveData("sp_PM_ProgramProviderGroup_Insert", param);
        }
    }
}
