using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Menu;

namespace EPROGRAM.DAL.Repositories.Menu
{
    public class MenuGroupRepository
    {
        public List<MenuGroupMasterDao> GetAll()
        {
            var list = new List<MenuGroupMasterDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable2("sp_MenuGroupMaster_GetAll", null);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapMaster(row));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public MenuGroupMasterDao? GetById(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@MenuGroupMasterId", id)
                };

                DataTable? dt = db.GetDataTable("sp_MenuGroupMaster_GetById", param);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                return MapMaster(dt.Rows[0]);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public MenuGroupMasterDao? GetByRoleId(int userRoleId)
        {
            // Use existing GetAll() result to avoid hard dependency on an extra SP.
            // This makes role-wise auto-load work even when sp_MenuGroupMaster_GetByRoleId is not deployed.
            var all = GetAll();
            return all
                .Where(x => (x.UserRoleId ?? 0) == userRoleId)
                .OrderByDescending(x => x.MenuGroupMasterId)
                .FirstOrDefault();
        }

        public List<MenuGroupDetailDao> GetDetailsByMaster(int masterId)
        {
            var list = new List<MenuGroupDetailDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@MenuGroupMasterId", masterId)
                };

                DataTable? dt = db.GetDataTable("sp_MenuGroupDetail_GetByMaster", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapDetail(row));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<MenuItemDao> GetMenuItems(int moduleId)
        {
            var list = new List<MenuItemDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ModuleId", moduleId)
                };

                DataTable? dt = db.GetDataTable("sp_MenuGroupMenuItem_GetAll", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapMenuItem(row));
                }

                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public int SaveWithDetails(MenuGroupMasterDao model, int currentUserId)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                bool isNew = model.MenuGroupMasterId == 0;
                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.MenuGroupMasterId = Insert(model, db);
                    if (model.MenuGroupMasterId <= 0)
                        throw new InvalidOperationException("Failed to create menu group.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = Update(model, db);
                    if (!ok)
                        throw new InvalidOperationException("Update failed.");
                }

                foreach (var detail in (model.Details ?? new List<MenuGroupDetailDao>()))
                {
                    if (!detail.CanAdd && !detail.CanEdit && !detail.CanView)
                        continue;

                    detail.MenuGroupMasterId = model.MenuGroupMasterId;
                    InsertDetail(detail, db);
                }

                db.SqlConnectionClose();
                return model.MenuGroupMasterId;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public bool Delete(int id)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@MenuGroupMasterId", id)
                };

                bool ok = db.DeleteData("sp_MenuGroupMaster_Delete", param);
                db.SqlConnectionClose();
                return ok;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private int Insert(MenuGroupMasterDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@UserRoleId", (object?)entity.UserRoleId ?? DBNull.Value),
                new SqlParameter("@EntryBy", (object?)entity.EntryBy ?? DBNull.Value)
            };

            return db.SaveDataReturnPrimaryKey("sp_MenuGroupMaster_Insert", param);
        }

        private bool Update(MenuGroupMasterDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@MenuGroupMasterId", entity.MenuGroupMasterId),
                new SqlParameter("@UserRoleId", (object?)entity.UserRoleId ?? DBNull.Value),
                new SqlParameter("@IsActive", entity.IsActive),
                new SqlParameter("@UpdateBy", (object?)entity.UpdateBy ?? DBNull.Value)
            };

            return db.UpdateData("sp_MenuGroupMaster_Update", param);
        }

        private void DeleteDetailsByMaster(int masterId, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@MenuGroupMasterId", masterId)
            };

            db.DeleteData("sp_MenuGroupDetail_DeleteByMaster", param);
        }

        private int InsertDetail(MenuGroupDetailDao entity, DataAccessManager db)
        {
            var param = new List<SqlParameter>
            {
                new SqlParameter("@MenuGroupMasterId", entity.MenuGroupMasterId),
                new SqlParameter("@MenuId", entity.MenuId),
                new SqlParameter("@CanAdd", entity.CanAdd),
                new SqlParameter("@CanEdit", entity.CanEdit),
                new SqlParameter("@CanView", entity.CanView),
                new SqlParameter("@CanDelete", entity.CanDelete)
            };

            return db.SaveDataReturnPrimaryKey("sp_MenuGroupDetail_Insert", param);
        }

        private MenuGroupMasterDao MapMaster(DataRow row)
        {
            return new MenuGroupMasterDao
            {
                MenuGroupMasterId = row.Field<int>("MenuGroupMasterId"),
                UserRoleId = row.Table.Columns.Contains("UserRoleId")
                    ? row.Field<int?>("UserRoleId")
                    : row.Table.Columns.Contains("RoleId")
                        ? row.Field<int?>("RoleId")
                    : null,
                RoleName = row.Table.Columns.Contains("RoleName")
                    ? row.Field<string?>("RoleName")
                    : null,
                GroupName = row.Table.Columns.Contains("GroupName")
                    ? row.Field<string>("GroupName") ?? string.Empty
                    : (row.Table.Columns.Contains("RoleName")
                        ? row.Field<string>("RoleName") ?? string.Empty
                        : string.Empty),
                GroupDescription = row.Table.Columns.Contains("GroupDescription")
                    ? row.Field<string?>("GroupDescription")
                    : null,
                IsActive = row.Table.Columns.Contains("IsActive")
                    ? row.Field<bool>("IsActive")
                    : true,
                EntryBy = row.Table.Columns.Contains("EntryBy")
                    ? row.Field<int?>("EntryBy")
                    : null,
                EntryDate = row.Table.Columns.Contains("EntryDate")
                    ? row.Field<DateTime?>("EntryDate")
                    : null,
                UpdateBy = row.Table.Columns.Contains("UpdateBy")
                    ? row.Field<int?>("UpdateBy")
                    : null,
                UpdateDate = row.Table.Columns.Contains("UpdateDate")
                    ? row.Field<DateTime?>("UpdateDate")
                    : null,
                TotalMenus = row.Table.Columns.Contains("TotalMenus")
                    ? row.Field<int>("TotalMenus")
                    : 0
            };
        }

        private MenuGroupDetailDao MapDetail(DataRow row)
        {
            return new MenuGroupDetailDao
            {
                MenuGroupDetailId = row.Table.Columns.Contains("MenuGroupDetailId")
                    ? row.Field<int>("MenuGroupDetailId")
                    : 0,
                MenuGroupMasterId = row.Field<int>("MenuGroupMasterId"),
                MenuId = row.Field<int>("MenuId"),
                CanAdd = row.Table.Columns.Contains("CanAdd") && row.Field<bool>("CanAdd"),
                CanEdit = row.Table.Columns.Contains("CanEdit") && row.Field<bool>("CanEdit"),
                CanView = row.Table.Columns.Contains("CanView") && row.Field<bool>("CanView"),
                CanDelete = row.Table.Columns.Contains("CanDelete") && row.Field<bool>("CanDelete")
            };
        }

        private MenuItemDao MapMenuItem(DataRow row)
        {
            return new MenuItemDao
            {
                MenuId = row.Field<int>("MenuId"),
                SectionName = row.Table.Columns.Contains("SectionName")
                    ? row.Field<string>("SectionName") ?? string.Empty
                    : string.Empty,
                MenuName = row.Field<string>("MenuName") ?? string.Empty,
                ControllerName = row.Table.Columns.Contains("ControllerName")
                    ? row.Field<string?>("ControllerName")
                    : null,
                ActionName = row.Table.Columns.Contains("ActionName")
                    ? row.Field<string?>("ActionName")
                    : null,
                ModuleId = row.Table.Columns.Contains("ModuleId")
                    ? row.Field<int>("ModuleId")
                    : 0,
                MenuStep = row.Table.Columns.Contains("MenuStep")
                    ? row.Field<int>("MenuStep")
                    : 0,
                ParentId = row.Table.Columns.Contains("ParentId")
                    ? row.Field<int>("ParentId")
                    : 0,
                MenuSL = row.Table.Columns.Contains("MenuSL")
                    ? row.Field<int>("MenuSL")
                    : 0,
                SubMenuSL = row.Table.Columns.Contains("SubMenuSL")
                    ? row.Field<int>("SubMenuSL")
                    : 0
            };
        }
    }
}
