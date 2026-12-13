using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.EventManagement;

namespace EPROGRAM.DAL.Repositories.EventManagement
{
    public class EventRepository
    {
        public List<EventDao> GetAll()
        {
            var list = new List<EventDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_PM_Event_GetAll");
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

        public EventDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@EventId", id)
                };

                DataTable? dt = db.GetDataTable("sp_PM_Event_GetById", p);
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

        public int Insert(EventDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@EventName", entity.EventName),
                    new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value),
                    new SqlParameter("@NewId", SqlDbType.Int) { Direction = ParameterDirection.Output }
                };

                db.SaveData("sp_PM_Event_Insert", p);
                db.SqlConnectionClose();

                return Convert.ToInt32(p[^1].Value);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Update(EventDao entity)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@EventId", entity.EventId),
                    new SqlParameter("@EventName", entity.EventName),
                    new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
                };

                bool ok = db.UpdateData("sp_PM_Event_Update", p);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool IsNameExists(string eventName, int excludeId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var p = new List<SqlParameter>
                {
                    new SqlParameter("@EventName", eventName),
                    new SqlParameter("@ExcludeId", excludeId)
                };

                DataTable? dt = db.GetDataTable("sp_PM_Event_IsNameExists", p);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0) return false;
                return Convert.ToInt32(dt.Rows[0]["IsExists"]) == 1;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private EventDao MapRow(DataRow row)
        {
            return new EventDao
            {
                EventId = row.Field<int>("EventId"),
                EventName = row.Field<string>("EventName") ?? string.Empty,
                EntryBy = row.Table.Columns.Contains("EntryBy") ? row.Field<int?>("EntryBy") : null,
                EntryDate = row.Table.Columns.Contains("EntryDate") ? row.Field<DateTime?>("EntryDate") : null,
                UpdateBy = row.Table.Columns.Contains("UpdateBy") ? row.Field<int?>("UpdateBy") : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate") ? row.Field<DateTime?>("UpdateDate") : null
            };
        }
    }
}
