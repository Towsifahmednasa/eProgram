using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Network;

namespace EPROGRAM.DAL.Repositories.Network
{
    public class NetworkRepository
    {
        public List<NetworkDao> GetAll()
        {
            var list = new List<NetworkDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Network_GetAll");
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

        public NetworkDao? GetById(int networkId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@NetworkId", networkId)
                };

                DataTable? dt = db.GetDataTable("sp_Network_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return null;

                return MapRow(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int Insert(NetworkDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                int newId = Insert(entity, db);
                db.SqlConnectionClose();
                return newId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int Insert(NetworkDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@NetworkName", (object?)entity.NetworkName ?? DBNull.Value),
                new SqlParameter("@NetworkShortName", (object?)entity.NetworkShortName ?? DBNull.Value),
                new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_Network_Insert", param);
        }

        public bool Update(NetworkDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool ok = Update(entity, db);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(NetworkDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@NetworkId", entity.NetworkId),
                new SqlParameter("@NetworkName", (object?)entity.NetworkName ?? DBNull.Value),
                new SqlParameter("@NetworkShortName", (object?)entity.NetworkShortName ?? DBNull.Value),
                new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
            };

            return db.UpdateData("sp_Network_Update", param);
        }

        public bool Delete(int networkId, int? updateBy)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@NetworkId", networkId),
                    new SqlParameter("@UpdateBy", (object?)updateBy ?? DBNull.Value)
                };

                bool ok = db.DeleteData("sp_Network_Delete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<int> GetProgramIdsByNetwork(int networkId)
        {
            var list = new List<int>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@NetworkId", networkId)
                };

                DataTable? dt = db.GetDataTable("sp_NetworkProgramDetail_GetByNetwork", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(row.Field<int>("ProgramId"));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void SaveProgramsByNetwork(int networkId, List<int> programIds)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                SaveProgramsByNetwork(networkId, programIds, db);
                db.SqlConnectionClose();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public void SaveProgramsByNetwork(int networkId, List<int> programIds, DataAccessManager db)
        {
            var idsCsv = string.Join(",", programIds ?? new List<int>());
            var param = new List<SqlParameter>
            {
                new SqlParameter("@NetworkId", networkId),
                new SqlParameter("@ProgramIds", (object?)idsCsv ?? DBNull.Value)
            };

            db.SaveData("sp_NetworkProgramDetail_Insert", param);
        }

        public int SaveWithPrograms(NetworkDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool isNew = model.NetworkId == 0;
                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.NetworkId = Insert(model, db);
                    if (model.NetworkId <= 0)
                        throw new InvalidOperationException("Failed to create network.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = Update(model, db);
                    if (!ok)
                        throw new InvalidOperationException("Update failed.");
                }

                var ids = model.ProgramIds ?? new List<int>();
                SaveProgramsByNetwork(model.NetworkId, ids, db);

                db.SqlConnectionClose();
                return model.NetworkId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<NetworkProgramDDLDao> GetProgramDDL()
        {
            var list = new List<NetworkProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>();
                DataTable? dt = db.GetDataTable("sp_PM_Program_DDL", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new NetworkProgramDDLDao
                    {
                        ProgramId = r.Table.Columns.Contains("ProgramId") ? r.Field<int>("ProgramId") : 0,
                        ProgramName = r.Table.Columns.Contains("ProgramName") ? (r.Field<string>("ProgramName") ?? "") : ""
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

        public bool IsNameExists(string networkName, int excludeId)
        {
            if (string.IsNullOrWhiteSpace(networkName))
                return false;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_Network_GetAll");
                db.SqlConnectionClose();

                if (dt == null) return false;

                string target = networkName.Trim();

                foreach (DataRow row in dt.Rows)
                {
                    int id = GetValue<int?>(row, "NetworkId") ?? 0;
                    if (id == excludeId) continue;

                    string name = GetValue<string>(row, "NetworkName") ?? string.Empty;
                    if (string.Equals(name.Trim(), target, StringComparison.OrdinalIgnoreCase))
                        return true;
                }

                return false;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private NetworkDao MapRow(DataRow row)
        {
            return new NetworkDao
            {
                NetworkId = GetValue<int?>(row, "NetworkId") ?? 0,
                NetworkName = GetValue<string>(row, "NetworkName") ?? string.Empty,
                NetworkShortName = GetValue<string>(row, "NetworkShortName") ?? string.Empty,
                EntryBy = GetValue<int?>(row, "EntryBy"),
                EntryDate = GetValue<DateTime?>(row, "EntryDate", "EntryDateTime"),
                UpdateBy = GetValue<int?>(row, "UpdateBy"),
                UpdateDate = GetValue<DateTime?>(row, "UpdateDate", "UpdateDateTime"),
                ProgramCount = GetValue<int?>(row, "ProgramCount") ?? 0
            };
        }

        private T? GetValue<T>(DataRow row, params string[] columnNames)
        {
            foreach (var col in columnNames)
            {
                if (row.Table.Columns.Contains(col))
                {
                    object val = row[col];
                    if (val != null && val != DBNull.Value)
                    {
                        return (T)val;
                    }
                }
            }

            return default;
        }
    }
}
