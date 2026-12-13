using System;

namespace EPROGRAM.DAO.Entities.Product
{
    public class ProductCategoryDao
    {
        public int ProductCategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int? EntryBy { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }

        public bool HasChild { get; set; }
        public bool HasActiveChild { get; set; }
    }
}
