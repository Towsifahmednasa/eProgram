using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Menu
{
    public class MenuGroupMasterDao
    {
        public int MenuGroupMasterId { get; set; }
        public int? UserRoleId { get; set; }
        public string? RoleName { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string? GroupDescription { get; set; }
        public bool IsActive { get; set; } = true;

        public int? EntryBy { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }

        public int TotalMenus { get; set; }
        public List<MenuGroupDetailDao> Details { get; set; } = new();
    }

    public class MenuGroupDetailDao
    {
        public int MenuGroupDetailId { get; set; }
        public int MenuGroupMasterId { get; set; }
        public int MenuId { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanView { get; set; }
        public bool CanDelete { get; set; }
    }

    public class MenuItemDao
    {
        public int MenuId { get; set; }
        public string SectionName { get; set; } = string.Empty;
        public string MenuName { get; set; } = string.Empty;
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public int ModuleId { get; set; }
        public int MenuStep { get; set; }
        public int ParentId { get; set; }
        public int MenuSL { get; set; }
        public int SubMenuSL { get; set; }
    }
}
