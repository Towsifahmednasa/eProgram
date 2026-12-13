using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ErrorLog;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAL.Repositories.ErrorLog
{
    public class ErrorLogRepository
    {
        public void Save(ErrorLogDao log)
        {
            var db = new DataAccessManager();

            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);   // or ControlPanel / other DB

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Application", (object?)log.Application ?? DBNull.Value),
                    new SqlParameter("@Level",       (object?)log.Level       ?? DBNull.Value),
                    new SqlParameter("@Message",     (object?)log.Message     ?? DBNull.Value),
                    new SqlParameter("@Exception",   (object?)log.Exception   ?? DBNull.Value),
                    new SqlParameter("@StackTrace",  (object?)log.StackTrace  ?? DBNull.Value),
                    new SqlParameter("@Url",         (object?)log.Url         ?? DBNull.Value),
                    new SqlParameter("@HttpMethod",  (object?)log.HttpMethod  ?? DBNull.Value),
                    new SqlParameter("@UserName",    (object?)log.UserName    ?? DBNull.Value),
                    new SqlParameter("@IpAddress",   (object?)log.IpAddress   ?? DBNull.Value),
                    new SqlParameter("@UserAgent",   (object?)log.UserAgent   ?? DBNull.Value)
                };

                db.SaveData("sp_System_ErrorLog_Insert", parameters);
                db.SqlConnectionClose(); // commit
            }
            catch
            {
                db.SqlConnectionClose(true); // rollback
                throw;
            }
        }
    }
}
