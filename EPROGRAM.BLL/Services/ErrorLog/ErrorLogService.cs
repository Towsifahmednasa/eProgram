using EPROGRAM.BLL.Interfaces.ErrorLog;
using EPROGRAM.DAL.Repositories.ErrorLog;
using EPROGRAM.DAO.Entities;
using EPROGRAM.DAO.Entities.ErrorLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Services.ErrorLog
{
    public class ErrorLogService : IErrorLogService
    {
        private readonly ErrorLogRepository _repo;

        public ErrorLogService(ErrorLogRepository repo)
        {
            _repo = repo;
        }

        public void LogException(ErrorLogDao log)
        {
            // future: add any extra business rules here
            _repo.Save(log);
        }
    }
}
