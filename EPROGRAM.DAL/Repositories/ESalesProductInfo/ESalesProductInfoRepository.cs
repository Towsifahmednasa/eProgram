using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.ESalesProductInfo;

namespace EPROGRAM.DAL.Repositories.ESalesProductInfo
{
    public class ESalesProductInfoRepository
    {
        public (List<ESalesProductInfoListRowDao> Rows, int Total) GetList(ESalesProductInfoListFilterDao filter)
        {
            var rows = new List<ESalesProductInfoListRowDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", SqlDbType.Date) { Value = (object?)filter.FromDate?.Date ?? DBNull.Value },
                    new SqlParameter("@ToDate", SqlDbType.Date) { Value = (object?)filter.ToDate?.Date ?? DBNull.Value }
                };

                DataTable? table = db.GetDataTable("sp_ESalesProductInfo_GetList", parameters);
                db.SqlConnectionClose();

                if (table == null || table.Rows.Count == 0)
                    return (rows, 0);

                foreach (DataRow row in table.Rows)
                    rows.Add(MapRow(row));

                return (rows, rows.Count);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public ESalesProductInfoListRowDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? table = db.GetDataTable(
                    "sp_ESalesProductInfo_GetById",
                    new List<SqlParameter>
                    {
                        new SqlParameter("@ProductMaterialInfoIntrigrationId", SqlDbType.Int) { Value = id }
                    });
                db.SqlConnectionClose();

                return table == null || table.Rows.Count == 0 ? null : MapRow(table.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(ESalesProductInfoUpdateDao model, out int affectedRows)
        {
            affectedRows = 0;
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@ProductMaterialInfoIntrigrationId", SqlDbType.Int) { Value = model.ProductMaterialInfoIntrigrationId },
                    NullableDecimalParameter("@TPPrice", 18, 2, model.TPPrice),
                    NullableDecimalParameter("@MRPPrice", 18, 2, model.MRPPrice),
                    NullableDecimalParameter("@CostPrice", 18, 4, model.CostPrice),
                    NullableDecimalParameter("@Convertion", 18, 4, model.Convertion),
                    new SqlParameter("@AffectedRows", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                bool saved = db.SaveData("sp_ESalesProductInfo_Update", parameters);
                db.SqlConnectionClose();

                if (parameters[5].Value != DBNull.Value)
                    affectedRows = Convert.ToInt32(parameters[5].Value);

                return saved;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private static ESalesProductInfoListRowDao MapRow(DataRow row)
        {
            return new ESalesProductInfoListRowDao
            {
                ProductMaterialInfoIntrigrationId = GetInt(row, "ProductMaterialInfoIntrigrationId") ?? 0,
                ProductCode = GetString(row, "ProductCode"),
                ProductName = GetString(row, "ProductName"),
                BaseUnit = GetString(row, "BaseUnit"),
                SalesUnit = GetString(row, "sales_unit"),
                ProductType = GetString(row, "ProductType"),
                TPPrice = GetDecimal(row, "TPPrice"),
                MRPPrice = GetDecimal(row, "MRPPrice"),
                PackSize = GetString(row, "PackSize"),
                ShippingCartonSize = GetString(row, "ShippingCartonSize"),
                PerUnitCOGSPrice = GetDecimal(row, "PerUnitCOGSPrice"),
                CreateDateTime = GetDateTime(row, "CreateDateTime"),
                UpdateDateTime = GetDateTime(row, "UpdateDateTime"),
                EntryDate = GetDateTime(row, "EntryDate"),
                CostPrice = GetDecimal(row, "CostPrice"),
                Convertion = GetDecimal(row, "convertion"),
                Brand = GetString(row, "Brand"),
                Variant = GetString(row, "Variant"),
                ProductCategory = GetString(row, "ProductCategory")
            };
        }

        private static string GetString(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToString(row[column]) ?? string.Empty
                : string.Empty;
        }

        private static int? GetInt(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToInt32(row[column])
                : null;
        }

        private static decimal? GetDecimal(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToDecimal(row[column])
                : null;
        }

        private static DateTime? GetDateTime(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToDateTime(row[column])
                : null;
        }

        private static SqlParameter NullableDecimalParameter(string name, byte precision, byte scale, decimal? value)
        {
            return new SqlParameter(name, SqlDbType.Decimal)
            {
                Precision = precision,
                Scale = scale,
                Value = (object?)value ?? DBNull.Value
            };
        }

    }
}
