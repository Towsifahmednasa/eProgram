using EPROGRAM.DAO.Entities;
using EPROGRAM.DAO.Entities.ErrorLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Interfaces.ErrorLog
{
    public interface IErrorLogService
    {
        void LogException(ErrorLogDao log);
    }
}
