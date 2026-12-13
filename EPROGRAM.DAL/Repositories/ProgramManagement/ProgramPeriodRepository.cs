using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    public class ProgramPeriodRepository
    {
        public List<ProgramPeriodDao> GetByProgramId(int programId)
        {
            var list = new List<ProgramPeriodDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", programId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_ProgramPeriod_GetByProgramId", param);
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

        public int Insert(ProgramPeriodDao entity)
        {
            var db = new DataAccessManager();

            try
            {
                var param = BuildParams(entity, includeId: false);

                int newId = db.SaveDataReturnPrimaryKey("sp_PM_ProgramPeriod_Insert", param);
                return newId;
            }
            catch
            {
                throw;
            }
        }

        public int Insert(ProgramPeriodDao entity, DataAccessManager db)
        {
            var param = BuildParams(entity, includeId: false);
            return db.SaveDataReturnPrimaryKey("sp_PM_ProgramPeriod_Insert", param);
        }

        public bool Update(ProgramPeriodDao entity)
        {
            var db = new DataAccessManager();

            try
            {
                var param = BuildParams(entity, includeId: true);

                bool ok = db.UpdateData("sp_PM_ProgramPeriod_Update", param);
                return ok;
            }
            catch
            {
                throw;
            }
        }

        public bool Update(ProgramPeriodDao entity, DataAccessManager db)
        {
            var param = BuildParams(entity, includeId: true);
            return db.UpdateData("sp_PM_ProgramPeriod_Update", param);
        }

        private static List<SqlParameter> BuildParams(ProgramPeriodDao entity, bool includeId)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProgramId", (object?)entity.ProgramId ?? DBNull.Value),
                new SqlParameter("@ContactPeriodFrom", (object?)entity.ContactPeriodFrom ?? DBNull.Value),
                new SqlParameter("@ContactPeriodTo", (object?)entity.ContactPeriodTo ?? DBNull.Value),
                new SqlParameter("@ProjectFundingAmount", (object?)entity.ProjectFundingAmount ?? DBNull.Value),
                new SqlParameter("@PeriodStatus", (object?)entity.PeriodStatus ?? DBNull.Value)
            };

            if (includeId)
            {
                param.Insert(0, new SqlParameter("@ProgramPeriodId", entity.ProgramPeriodId));
            }

            return param;
        }

        private static ProgramPeriodDao MapRow(DataRow row)
        {
            return new ProgramPeriodDao
            {
                ProgramPeriodId = GetValue<int>(row, "ProgramPeriodId"),
                ProgramId = GetValue<int?>(row, "ProgramId"),
                ContactPeriodFrom = GetValue<DateTime?>(row, "ContactPeriodFrom"),
                ContactPeriodTo = GetValue<DateTime?>(row, "ContactPeriodTo"),
                ProjectFundingAmount = GetValue<decimal?>(row, "ProjectFundingAmount"),
                PeriodStatus = GetValue<string>(row, "PeriodStatus")
            };
        }

        private static T? GetValue<T>(DataRow row, string columnName)
        {
            if (row.Table.Columns.Contains(columnName))
            {
                object val = row[columnName];
                if (val != null && val != DBNull.Value)
                {
                    return (T)val;
                }
            }

            return default;
        }
    }
}
