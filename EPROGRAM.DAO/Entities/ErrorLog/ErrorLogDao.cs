using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.ErrorLog
{
    public class ErrorLogDao
    {
        public int ErrorLogId { get; set; }
        public string? Application { get; set; }
        public string? Level { get; set; }
        public string? Message { get; set; }
        public string? Exception { get; set; }
        public string? StackTrace { get; set; }
        public string? Url { get; set; }
        public string? HttpMethod { get; set; }
        public string? UserName { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
