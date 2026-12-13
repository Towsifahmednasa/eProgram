using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Provider;

namespace EPROGRAM.DAL.Repositories.Provider
{
    public class ProviderTransferRepository
    {
        public bool TransferProviders(int fromUserId, int toUserId, IEnumerable<int> providerIds, int currentUserId)
        {
            var ids = (providerIds ?? new List<int>())
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (ids.Count == 0) return false;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@FromUserId", fromUserId),
                    new SqlParameter("@ToUserId", toUserId),
                    new SqlParameter("@ProviderIdsCsv", string.Join(",", ids)),
                    new SqlParameter("@UserId", currentUserId)
                };

                bool ok = db.UpdateData("sp_UserWiseProviderAssign_Transfer", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }
        public List<ProviderTransferRowDao> GetProvidersByUser(int userId)
        {
            var list = new List<ProviderTransferRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", userId)
                };

                DataTable? dt = db.GetDataTable("sp_ProviderTransfer_GetByFromUser", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProviderTransferRowDao
                    {
                        ProviderId = row.Table.Columns.Contains("ProviderId") ? row.Field<int>("ProviderId") : 0,
                        ProviderCode = row.Table.Columns.Contains("ProviderCode") ? (row.Field<string>("ProviderCode") ?? "") : "",
                        ProviderName = row.Table.Columns.Contains("ProviderName") ? (row.Field<string>("ProviderName") ?? "") : "",
                        MobileNo = row.Table.Columns.Contains("MobileNo") ? (row.Field<string>("MobileNo") ?? "") : "",
                        Address = row.Table.Columns.Contains("Address") ? (row.Field<string>("Address") ?? "") : "",
                        ProgramName = row.Table.Columns.Contains("ProgramName") ? (row.Field<string>("ProgramName") ?? "") : "",
                        ThanaName = row.Table.Columns.Contains("ThanaName") ? (row.Field<string>("ThanaName") ?? "") : "",
                        DistrictName = row.Table.Columns.Contains("DistrictName") ? (row.Field<string>("DistrictName") ?? "") : "",
                        DivisionName = row.Table.Columns.Contains("DivisionName") ? (row.Field<string>("DivisionName") ?? "") : "",
                        ProgramId = row.Table.Columns.Contains("ProgramId") ? row.Field<int>("ProgramId") : 0,
                        ThanaId = row.Table.Columns.Contains("ThanaId") && row["ThanaId"] != DBNull.Value ? Convert.ToInt32(row["ThanaId"]) : null,
                        DistrictId = row.Table.Columns.Contains("DistrictId") && row["DistrictId"] != DBNull.Value ? Convert.ToInt32(row["DistrictId"]) : null,
                        DivisionId = row.Table.Columns.Contains("DivisionId") && row["DivisionId"] != DBNull.Value ? Convert.ToInt32(row["DivisionId"]) : null,
                        AreaOfficeId = row.Table.Columns.Contains("AreaOfficeId") && row["AreaOfficeId"] != DBNull.Value ? Convert.ToInt32(row["AreaOfficeId"]) : null,
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName") ? (row.Field<string>("AreaOfficeName") ?? "") : "",
                        RegionalOfficeId = row.Table.Columns.Contains("RegionalOfficeId") && row["RegionalOfficeId"] != DBNull.Value ? Convert.ToInt32(row["RegionalOfficeId"]) : null,
                        RegionalOfficeName = row.Table.Columns.Contains("RegionalOfficeName") ? (row.Field<string>("RegionalOfficeName") ?? "") : "",
                        DivisionalOfficeId = row.Table.Columns.Contains("DivisionalOfficeId") && row["DivisionalOfficeId"] != DBNull.Value ? Convert.ToInt32(row["DivisionalOfficeId"]) : null,
                        DivisionalOfficeName = row.Table.Columns.Contains("DivisionalOfficeName") ? (row.Field<string>("DivisionalOfficeName") ?? "") : ""
                    });
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }
    }
}
