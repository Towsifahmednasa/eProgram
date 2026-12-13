using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.Web.Models.Menu;

namespace EPROGRAM.Web.Services
{
    public class MenuService
    {
        private const int ModuleId = 14;
        private const int IsMvcFlag = 1;

        public List<MenuStepOne> GetMenuStepOne(int userId)
        {
            var menuOperations = GetMenuOperationsFromDb(userId);

            var stepOneList = menuOperations
                .Where(x => x.MenuStep == 1 && x.ParentId == 0)
                .OrderBy(x => x.MenuSL > 0 ? x.MenuSL : x.SL)
                .Select(x => new MenuStepOne
                {
                    SL = x.SL,
                    MenuName = x.MenuName,
                    ControllerName = x.ControllerName,
                    ActionName = x.ActionName,
                    IconClass = x.IconClass,
                    MenuStepTwoList = GetMenuStepTwo(x.SL, menuOperations)
                })
                .ToList();

            return stepOneList;
        }

        private List<MenuOperation> GetMenuOperationsFromDb(int userId)
        {
            var list = new List<MenuOperation>();
            if (userId <= 0) return list;

            var db = new DataAccessManager();
            try
            {
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ModuleId", ModuleId),
                    new SqlParameter("@IsMVC", IsMvcFlag),
                    new SqlParameter("@LoginUserId", userId)
                };

                DataTable? dt = db.GetDataTable("sp_Select_Menu_Step_WithUserAccess_SingleExe", param);
                db.SqlConnectionClose();

                if (dt == null) return list;

                foreach (DataRow row in dt.Rows)
                {
                    int menuStep = GetInt(row, "MenuStep");
                    string menuName = row.Table.Columns.Contains("MenuName")
                        ? Convert.ToString(row["MenuName"]) ?? ""
                        : (row.Table.Columns.Contains("ManuName") ? Convert.ToString(row["ManuName"]) ?? "" : "");

                    // UI label override for submenu text.
                    if (menuName.Equals("Menu Group Setup", StringComparison.OrdinalIgnoreCase))
                    {
                        menuName = "Menu Permission";
                    }

                    var op = new MenuOperation
                    {
                        SL = GetInt(row, "SL"),
                        MenuSL = GetInt(row, "MenuSL"),
                        SubMenuSL = GetInt(row, "SubMenuSL"),
                        ParentId = GetInt(row, "ParantId"),
                        MenuStep = menuStep,
                        MenuName = menuName,
                        ControllerName = row.Table.Columns.Contains("ControllerName") ? row["ControllerName"] as string : null,
                        ActionName = row.Table.Columns.Contains("ActionName") ? row["ActionName"] as string : null,
                        IconClass = menuStep == 1 ? GetIconClass(menuName) : null
                    };

                    list.Add(op);
                }
            }
            catch
            {
                db.SqlConnectionClose(true);
                return new List<MenuOperation>();
            }

            // Hide removed/deprecated menu entries from sidebar even if old DB data exists.
            list = list
                .Where(x =>
                    !(x.MenuName ?? string.Empty).Equals("Menu Group Permission", StringComparison.OrdinalIgnoreCase) &&
                    !(x.ControllerName ?? string.Empty).Equals("MenuGroupPermission", StringComparison.OrdinalIgnoreCase) &&
                    !(x.ControllerName ?? string.Empty).Equals("StockAllocation", StringComparison.OrdinalIgnoreCase))
                .ToList();

            return list;
        }

        private static int GetInt(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName)) return 0;
            object? value = row[columnName];
            if (value == null || value == DBNull.Value) return 0;
            return Convert.ToInt32(value);
        }

        private List<MenuStepTwo> GetMenuStepTwo(int parentId, List<MenuOperation> menuOperations)
        {
            return menuOperations
                .Where(x => x.MenuStep == 2 && x.ParentId == parentId)
                .OrderBy(x => x.MenuSL > 0 ? x.MenuSL : x.SL)
                .Select(x => new MenuStepTwo
                {
                    SL = x.SL,
                    MenuName = x.MenuName,
                    ControllerName = x.ControllerName,
                    ActionName = x.ActionName,
                    MenuStepThreeList = GetMenuStepThree(x.SL, menuOperations)
                })
                .ToList();
        }

        private List<MenuStepThree> GetMenuStepThree(int parentId, List<MenuOperation> menuOperations)
        {
            return menuOperations
                .Where(x => x.MenuStep == 3 && x.ParentId == parentId)
                .OrderBy(x => x.SubMenuSL > 0 ? x.SubMenuSL : (x.MenuSL > 0 ? x.MenuSL : x.SL))
                .Select(x => new MenuStepThree
                {
                    SL = x.SL,
                    MenuName = x.MenuName,
                    ControllerName = x.ControllerName,
                    ActionName = x.ActionName
                })
                .ToList();
        }

        private static string GetIconClass(string menuName)
        {
            if (string.IsNullOrWhiteSpace(menuName)) return "ri-folder-line";

            return menuName switch
            {
                var x when x.Equals("Dashboard", StringComparison.OrdinalIgnoreCase) => "ri-home-3-line",
                var x when x.Equals("User Management", StringComparison.OrdinalIgnoreCase) => "ri-shield-user-line",
                var x when x.Equals("Hierarchy Management", StringComparison.OrdinalIgnoreCase) => "ri-git-branch-line",
                var x when x.Equals("Program Management", StringComparison.OrdinalIgnoreCase) => "ri-folders-line",
                var x when x.Equals("Provider Management", StringComparison.OrdinalIgnoreCase) => "ri-user-3-line",
                var x when x.Equals("Training Management", StringComparison.OrdinalIgnoreCase) => "ri-graduation-cap-line",
                var x when x.Equals("Inventory Management", StringComparison.OrdinalIgnoreCase) => "ri-archive-line",
                var x when x.Equals("Material Management", StringComparison.OrdinalIgnoreCase) => "ri-archive-2-line",
                var x when x.Equals("Checklist Management", StringComparison.OrdinalIgnoreCase) => "ri-list-check-2",
                _ => "ri-folder-line"
            };
        }
    }
}
