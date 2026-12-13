using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.DAO.Entities.Product
{
    public class ProductDao
    {
        public int ProductId { get; set; }
        public string? AsapProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int? UOMId { get; set; }
        public string UOM { get; set; } = string.Empty;
        public int? ProductCategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int? ProductTypeId { get; set; }
        public string ProductTypeName { get; set; } = string.Empty;

        public int? EntryBy { get; set; }

        public DateTime? EntryDate { get; set; }

        public int? UpdateBy { get; set; }

        public DateTime? UpdateDate { get; set; }

    }
}
