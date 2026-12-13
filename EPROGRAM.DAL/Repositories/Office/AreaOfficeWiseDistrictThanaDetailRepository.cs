using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Office;

namespace EPROGRAM.DAL.Repositories.Office
{
    public class AreaOfficeWiseDistrictThanaDetailRepository
    {
        public List<AreaOfficeWiseDistrictThanaDetailDao> GetByMaster(int masterId)
        {
            var list = new List<AreaOfficeWiseDistrictThanaDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeWiseDistrictThanaMasterId", masterId)
                };

                DataTable? dt =
                    db.GetDataTable("sp_AreaOfficeWiseDistrictThanaDetail_GetByMaster", param);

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

        public void DeleteByMaster(int masterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeWiseDistrictThanaMasterId", masterId)
                };

                db.DeleteData("sp_AreaOfficeWiseDistrictThanaDetail_DeleteByMaster", param);
                db.SqlConnectionClose();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void InsertDetail(AreaOfficeWiseDistrictThanaDetailDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeWiseDistrictThanaMasterId",
                        entity.AreaOfficeWiseDistrictThanaMasterId),
                    new SqlParameter("@DistrictId",
                        (object?)entity.DistrictId ?? DBNull.Value),
                    new SqlParameter("@ThanaId",
                        (object?)entity.ThanaId ?? DBNull.Value)
                };

                db.SaveData("sp_AreaOfficeWiseDistrictThanaDetail_Insert", param);
                db.SqlConnectionClose();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private AreaOfficeWiseDistrictThanaDetailDao MapRow(DataRow row)
        {
            var entity = new AreaOfficeWiseDistrictThanaDetailDao
            {
                AreaOfficeWiseDistrictThanaDetailId =
                    row.Table.Columns.Contains("AreaOfficeWiseDistrictThanaDetailId") &&
                    row["AreaOfficeWiseDistrictThanaDetailId"] != DBNull.Value
                        ? Convert.ToInt32(row["AreaOfficeWiseDistrictThanaDetailId"])
                        : 0,
                AreaOfficeWiseDistrictThanaMasterId =
                    row.Table.Columns.Contains("AreaOfficeWiseDistrictThanaMasterId") &&
                    row["AreaOfficeWiseDistrictThanaMasterId"] != DBNull.Value
                        ? Convert.ToInt32(row["AreaOfficeWiseDistrictThanaMasterId"])
                        : 0,

                DivisionId = row.Table.Columns.Contains("DivisionId")
                    ? row.Field<int?>("DivisionId")
                    : null,

                DistrictId = row.Table.Columns.Contains("DistrictId")
                    ? row.Field<int?>("DistrictId")
                    : null,

                ThanaId = row.Table.Columns.Contains("ThanaId")
                    ? row.Field<int?>("ThanaId")
                    : null
            };

            // ✅ Optional name columns from SP
            if (row.Table.Columns.Contains("DivisionName"))
                entity.DivisionName = Convert.ToString(row["DivisionName"]) ?? string.Empty;

            if (row.Table.Columns.Contains("DistrictName"))
                entity.DistrictName = Convert.ToString(row["DistrictName"]) ?? string.Empty;

            if (row.Table.Columns.Contains("ThanaName"))
                entity.ThanaName = Convert.ToString(row["ThanaName"]) ?? string.Empty;

            return entity;
        }

    }
}
