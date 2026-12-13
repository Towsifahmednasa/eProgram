using System;

namespace EPROGRAM.DAO.Entities.FullcareSalesReport
{
    public class FullcareSalesReportFilterDao
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Product { get; set; } = "FullCare - SMC";
    }
}
