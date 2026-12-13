using System;

namespace EPROGRAM.DAO.Entities.ESalesProductInfo
{
    public class ESalesProductInfoListFilterDao
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string SearchText { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
