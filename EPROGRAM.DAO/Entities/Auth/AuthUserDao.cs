using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Auth
{
    public class AuthUserDao
    {
        // ===== Primary key =====
        public int UserId { get; set; }

        // ===== Core identity (DB) =====
        public string UserCode { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string LoginName { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        public DateTime? ActiveInactiveDate { get; set; }

        public bool IsWebUser { get; set; }
        public bool IsAppsUser { get; set; }     // DB flag

        // convenience alias for UI/JS (IsAppUser)
        public bool IsAppUser
        {
            get => IsAppsUser;
            set => IsAppsUser = value;
        }

        public bool IsSuperAdmin { get; set; }

        // backward-compat alias used in older code/session naming
        public bool IsGlobalAccess
        {
            get => IsSuperAdmin;
            set => IsSuperAdmin = value;
        }

        public int? DefaultProjectId { get; set; }

        // NOTE: kept as simple scalar – no FK/navigation in DAO
        public int? UserRoleId { get; set; }
        public string RoleName { get; set; }

        public int? UserTypeId { get; set; }
        public int? EmpInfoId { get; set; }
        public int? CentralWarehouseId { get; set; }

        public bool IsMainDashboard { get; set; }
        public bool IsDepotDashboard { get; set; }
        public bool IsExpProduct { get; set; }

        public string? IMEI_One { get; set; }
        public string? IMEI_Two { get; set; }

        public string? DeviceInfo_1 { get; set; }
        public string? DeviceInfo_2 { get; set; }

        public string? OS_1 { get; set; }
        public string? OS_2 { get; set; }

        public string? OS_Version_1 { get; set; }
        public string? OS_Version_2 { get; set; }

        public DateTime? LastAccessTime_1 { get; set; }
        public DateTime? LastAccessTime_2 { get; set; }

        public string? AppVer_1 { get; set; }
        public string? AppVer_2 { get; set; }

        public DateTime? LastLoginOn { get; set; }

        // ===== Extra fields for new UserEntry UI (not necessarily DB columns yet) =====

    
        public string HrUserId { get; set; } = string.Empty;

        /// <summary>
        /// Hierarchy mappings from User Entry UI
        /// (can be populated via join or future columns).
        /// </summary>
        public int? ProgramId { get; set; }
        public List<int> ProgramIds { get; set; } = new();
        public string? ProgramName { get; set; }
        public int? Step { get; set; }
        public int? DesignationId { get; set; }
        public int? SupervisorId { get; set; }
        public int? DivisionId { get; set; }      // Divisional / Geo Division Id
        public int? RegionId { get; set; }        // Regional office / Geo region Id
        public int? AreaOfficeId { get; set; }
        public string? AreaOfficeIds { get; set; }

        // Display names (for list screens / join results)
        public string? DesignationName { get; set; }
        public string? SupervisorName { get; set; }
        public string? DivisionName { get; set; }
        public string? RegionName { get; set; }
        public string? AreaOfficeName { get; set; }
        public string? DivisionalOfficeName { get; set; }
        public string? RegionalOfficeName { get; set; }
        public string? DefaultProjectName { get; set; }

        // ===== Audit =====
        public int? EntryBy { get; set; }
        public DateTime EntryDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
