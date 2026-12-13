using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    public class WorkingWithOtherGroupRepository
    {
        public List<ProgramDDLDao> GetSupportedProjectDDL(int programId)
        {
            var list = new List<ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", programId)
                };

                DataTable? dt = db.GetDataTable("sp_Other Groups_ProjectIdBy_ProgramId_DDL", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProgramDDLDao
                    {
                        ProgramId = row.Table.Columns.Contains("ProgramId")
                            ? row.Field<int>("ProgramId")
                            : 0,
                        ProgramName = row.Table.Columns.Contains("ProgramName")
                            ? (row.Field<string>("ProgramName") ?? string.Empty)
                            : string.Empty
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
    }
}
