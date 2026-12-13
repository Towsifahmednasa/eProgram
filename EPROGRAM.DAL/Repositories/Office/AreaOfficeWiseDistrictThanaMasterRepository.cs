using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Office;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.Office
{
    public class AreaOfficeWiseDistrictThanaMasterRepository
    {
        public List<AreaOfficeWiseDistrictThanaMasterDao> GetAll(bool onlyActive)
        {
            var list = new List<AreaOfficeWiseDistrictThanaMasterDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@OnlyActive", onlyActive)
                };

                DataTable? dt =
                    db.GetDataTable("sp_AreaOfficeWiseDistrictThana_GetAll", param);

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

        public AreaOfficeWiseDistrictThanaMasterDao? GetById(int masterId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeWiseDistrictThanaMasterId", masterId)
                };

                DataTable? dt =
                    db.GetDataTable("sp_AreaOfficeWiseDistrictThana_GetById", param);

                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                return MapRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public AreaOfficeWiseDistrictThanaMasterDao? GetByAreaOffice(int areaOfficeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", areaOfficeId)
                };

                DataTable? dt =
                    db.GetDataTable("sp_AreaOfficeWiseDistrictThana_GetByAreaOffice", param);

                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                var first = dt.Rows[0];

                var master = new AreaOfficeWiseDistrictThanaMasterDao
                {
                    AreaOfficeWiseDistrictThanaMasterId = first.Table.Columns.Contains("AreaOfficeWiseDistrictThanaMasterId")
                        ? Convert.ToInt32(first["AreaOfficeWiseDistrictThanaMasterId"])
                        : 0,
                    DivisionalOfficeId = first.Table.Columns.Contains("DivisionalOfficeId") && first["DivisionalOfficeId"] != DBNull.Value
                        ? Convert.ToInt32(first["DivisionalOfficeId"])
                        : 0,
                    RegionalOfficeId = first.Table.Columns.Contains("RegionalOfficeId") && first["RegionalOfficeId"] != DBNull.Value
                        ? Convert.ToInt32(first["RegionalOfficeId"])
                        : 0,
                    AreaOfficeId = areaOfficeId,
                    GeoDivisionId = first.Table.Columns.Contains("GeoDivisionId") && first["GeoDivisionId"] != DBNull.Value
                        ? Convert.ToInt32(first["GeoDivisionId"])
                        : 0,
                    DivisionName = first.Table.Columns.Contains("DivisionName")
                        ? Convert.ToString(first["DivisionName"]) ?? string.Empty
                        : string.Empty
                };

                var seen = new HashSet<int>();
                foreach (DataRow row in dt.Rows)
                {
                    int thanaId = row.Table.Columns.Contains("ThanaId") && row["ThanaId"] != DBNull.Value
                        ? Convert.ToInt32(row["ThanaId"])
                        : 0;

                    if (thanaId <= 0 || seen.Contains(thanaId)) continue;
                    seen.Add(thanaId);

                    master.Details.Add(new AreaOfficeWiseDistrictThanaDetailDao
                    {
                        AreaOfficeWiseDistrictThanaMasterId = master.AreaOfficeWiseDistrictThanaMasterId,
                        DivisionId = row.Table.Columns.Contains("DivisionId") && row["DivisionId"] != DBNull.Value
                            ? Convert.ToInt32(row["DivisionId"])
                            : null,
                        DivisionName = row.Table.Columns.Contains("DivisionName")
                            ? Convert.ToString(row["DivisionName"]) ?? string.Empty
                            : string.Empty,
                        DistrictId = row.Table.Columns.Contains("DistrictId") && row["DistrictId"] != DBNull.Value
                            ? Convert.ToInt32(row["DistrictId"])
                            : null,
                        DistrictName = row.Table.Columns.Contains("DistrictName")
                            ? Convert.ToString(row["DistrictName"]) ?? string.Empty
                            : string.Empty,
                        ThanaId = thanaId,
                        ThanaName = row.Table.Columns.Contains("ThanaName")
                            ? Convert.ToString(row["ThanaName"]) ?? string.Empty
                            : string.Empty
                    });
                }

                return master;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int Insert(AreaOfficeWiseDistrictThanaMasterDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionalOfficeId", entity.DivisionalOfficeId),
                    new SqlParameter("@RegionalOfficeId",   entity.RegionalOfficeId),
                    new SqlParameter("@AreaOfficeId",       entity.AreaOfficeId),
                    new SqlParameter("@GeoDivisionId",      entity.GeoDivisionId),
                    new SqlParameter("@EntryBy",
                        (object?)entity.EntryBy ?? DBNull.Value)
                };

                int newId = db.SaveDataReturnPrimaryKey(
                    "sp_AreaOfficeWiseDistrictThanaMaster_Insert", param);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(AreaOfficeWiseDistrictThanaMasterDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeWiseDistrictThanaMasterId",
                        entity.AreaOfficeWiseDistrictThanaMasterId),
                    new SqlParameter("@DivisionalOfficeId", entity.DivisionalOfficeId),
                    new SqlParameter("@RegionalOfficeId",   entity.RegionalOfficeId),
                    new SqlParameter("@AreaOfficeId",       entity.AreaOfficeId),
                    new SqlParameter("@GeoDivisionId",      entity.GeoDivisionId),
                    new SqlParameter("@UpdateBy",
                        (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData(
                    "sp_AreaOfficeWiseDistrictThanaMaster_Update", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool SoftDelete(int masterId, int userId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeWiseDistrictThanaMasterId", masterId),
                    new SqlParameter("@UpdateBy", userId)
                };

                bool ok = db.UpdateData(
                    "sp_AreaOfficeWiseDistrictThanaMaster_SoftDelete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsTitleExists(int divisionalOfficeId, int regionalOfficeId, int areaOfficeId, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@DivisionalOfficeId", divisionalOfficeId),
                    new SqlParameter("@RegionalOfficeId",   regionalOfficeId),
                    new SqlParameter("@AreaOfficeId",       areaOfficeId),
                    new SqlParameter("@ExcludeId",          excludeId)
                };

                DataTable? dt = db.GetDataTable(
                    "sp_AreaOfficeWiseDistrictThanaMaster_IsExists",
                    param);

                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return false;

                int count = Convert.ToInt32(dt.Rows[0]["ExistsCount"]);
                return count > 0;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<AreaOfficeWiseDistrictThanaDuplicateDao> GetDuplicateThanas(int areaOfficeId, string thanaIdsCsv, int masterId)
        {
            var list = new List<AreaOfficeWiseDistrictThanaDuplicateDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@AreaOfficeId", areaOfficeId),
                    new SqlParameter("@ThanaIds", thanaIdsCsv ?? string.Empty),
                    new SqlParameter("@MasterId", masterId)
                };

                DataTable? dt = db.GetDataTable("sp_AreaOfficeWiseDistrictThana_CheckDuplicate", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AreaOfficeWiseDistrictThanaDuplicateDao
                    {
                        ThanaId = row.Table.Columns.Contains("ThanaId")
                            ? Convert.ToInt32(row["ThanaId"])
                            : 0,
                        ThanaName = row.Table.Columns.Contains("ThanaName")
                            ? Convert.ToString(row["ThanaName"]) ?? ""
                            : "",
                        AreaOfficeId = row.Table.Columns.Contains("AreaOfficeId")
                            ? Convert.ToInt32(row["AreaOfficeId"])
                            : 0,
                        AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName")
                            ? Convert.ToString(row["AreaOfficeName"]) ?? ""
                            : ""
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
        private AreaOfficeWiseDistrictThanaMasterDao MapRow(DataRow row)
        {
            var entity = new AreaOfficeWiseDistrictThanaMasterDao
            {
                AreaOfficeWiseDistrictThanaMasterId =
                    row.Field<int>("AreaOfficeWiseDistrictThanaMasterId"),

                DivisionalOfficeId = row.Table.Columns.Contains("DivisionalOfficeId") &&
                                     row["DivisionalOfficeId"] != DBNull.Value
                    ? Convert.ToInt32(row["DivisionalOfficeId"])
                    : 0,

                RegionalOfficeId = row.Table.Columns.Contains("RegionalOfficeId") &&
                                   row["RegionalOfficeId"] != DBNull.Value
                    ? Convert.ToInt32(row["RegionalOfficeId"])
                    : 0,

                AreaOfficeId = row.Table.Columns.Contains("AreaOfficeId") &&
                               row["AreaOfficeId"] != DBNull.Value
                    ? Convert.ToInt32(row["AreaOfficeId"])
                    : 0,

                GeoDivisionId = row.Table.Columns.Contains("GeoDivisionId") &&
                                row["GeoDivisionId"] != DBNull.Value
                    ? Convert.ToInt32(row["GeoDivisionId"])
                    : row.Table.Columns.Contains("DivisionId") &&
                      row["DivisionId"] != DBNull.Value
                        ? Convert.ToInt32(row["DivisionId"])
                        : 0,

                EntryBy = row.Table.Columns.Contains("EntryBy")
                    ? row.Field<int?>("EntryBy")
                    : null,

                EntryDateTime = row.Table.Columns.Contains("EntryDateTime")
                    ? row.Field<DateTime>("EntryDateTime")
                    : DateTime.MinValue,

                UpdateBy = row.Table.Columns.Contains("UpdateBy")
                    ? row.Field<int?>("UpdateBy")
                    : null,

                UpdateDateTime = row.Table.Columns.Contains("UpdateDateTime")
                    ? row.Field<DateTime?>("UpdateDateTime")
                    : null
            };

            // ? Optional name columns (if SP returns them)
            if (row.Table.Columns.Contains("DivisionalOfficeName"))
                entity.DivisionalOfficeName = Convert.ToString(row["DivisionalOfficeName"]) ?? string.Empty;

            if (row.Table.Columns.Contains("RegionalOfficeName"))
                entity.RegionalOfficeName = Convert.ToString(row["RegionalOfficeName"]) ?? string.Empty;

            if (row.Table.Columns.Contains("AreaOfficeName"))
                entity.AreaOfficeName = Convert.ToString(row["AreaOfficeName"]) ?? string.Empty;

            if (row.Table.Columns.Contains("DivisionName"))
                entity.DivisionName = Convert.ToString(row["DivisionName"]) ?? string.Empty;

            // ? ThanaCount from SP (for list badge)
            if (row.Table.Columns.Contains("ThanaCount") && row["ThanaCount"] != DBNull.Value)
                entity.ThanaCount = Convert.ToInt32(row["ThanaCount"]);

            return entity;
        }

    }
}
