using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Provider;

namespace EPROGRAM.DAL.Repositories.Provider
{
    public class ProgramWiseProviderDetailRepository
    {
        public List<ProgramWiseProviderDetailDao> GetByMaster(int masterId)
        {
            var list = new List<ProgramWiseProviderDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramWiseProviderMasterId", masterId)
                };

                DataTable? dt = db.GetDataTable("sp_ProgramWiseProviderDetail_GetByMaster", param);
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

        public void DeleteByMaster(int masterId, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProgramWiseProviderMasterId", masterId)
            };

            db.DeleteData("sp_ProgramWiseProviderDetail_DeleteByMaster", param);
        }

        public int Insert(ProgramWiseProviderDetailDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@ProgramWiseProviderMasterId", entity.ProgramWiseProviderMasterId),
                new SqlParameter("@ProviderId", entity.ProviderId)
            };

            return db.SaveDataReturnPrimaryKey("sp_ProgramWiseProviderDetail_Insert", param);
        }

        private ProgramWiseProviderDetailDao MapRow(DataRow row)
        {
            return new ProgramWiseProviderDetailDao
            {
                ProgramWiseProviderDetailId = row.Table.Columns.Contains("ProgramWiseProviderDetailId")
                    ? row.Field<int>("ProgramWiseProviderDetailId")
                    : 0,
                ProgramWiseProviderMasterId = row.Table.Columns.Contains("ProgramWiseProviderMasterId")
                    ? row.Field<int>("ProgramWiseProviderMasterId")
                    : 0,
                ProviderId = row.Table.Columns.Contains("ProviderId")
                    ? row.Field<int>("ProviderId")
                    : 0,
                ProviderCode = row.Table.Columns.Contains("ProviderCode")
                    ? (row.Field<string>("ProviderCode") ?? "")
                    : null,
                ProviderName = row.Table.Columns.Contains("ProviderName")
                    ? (row.Field<string>("ProviderName") ?? "")
                    : null,
                MobileNo = row.Table.Columns.Contains("MobileNo")
                    ? (row.Field<string>("MobileNo") ?? "")
                    : null
            };
        }
    }
}
