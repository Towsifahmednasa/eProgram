using System.Collections.Generic;
using EPROGRAM.Web.Models.Menu;

namespace EPROGRAM.Web.Services
{
    public static class MenuSeed
    {
        public static List<MenuOperation> GetMenuOperations()
        {
            return new List<MenuOperation>
            {
                // -------- Step 1 (Top level) --------
                new MenuOperation { SL = 1, MenuStep = 1, ParentId = 0, MenuName = "Dashboard", IconClass = "ri-home-3-line" },
                new MenuOperation { SL = 2, MenuStep = 1, ParentId = 0, MenuName = "User Management", IconClass = "ri-shield-user-line" },
                new MenuOperation { SL = 3, MenuStep = 1, ParentId = 0, MenuName = "Hierarchy Management", IconClass = "ri-git-branch-line" },
                new MenuOperation { SL = 4, MenuStep = 1, ParentId = 0, MenuName = "Program Management", IconClass = "ri-folders-line" },
                new MenuOperation { SL = 5, MenuStep = 1, ParentId = 0, MenuName = "Provider Management", IconClass = "ri-user-3-line" },
                new MenuOperation { SL = 6, MenuStep = 1, ParentId = 0, MenuName = "Training Management", IconClass = "ri-graduation-cap-line" },
                new MenuOperation { SL = 7, MenuStep = 1, ParentId = 0, MenuName = "Inventory Management", IconClass = "ri-archive-line" },
                new MenuOperation { SL = 8, MenuStep = 1, ParentId = 0, MenuName = "Material Management", IconClass = "ri-archive-2-line" },
                new MenuOperation { SL = 9, MenuStep = 1, ParentId = 0, MenuName = "Checklist Management", IconClass = "ri-list-check-2" },

                // -------- Step 2 (Dashboard) --------
                new MenuOperation { SL = 101, MenuStep = 2, ParentId = 1, MenuName = "CEO Dashboard", ControllerName = "Dashboard", ActionName = "CeoDashboard" },
                new MenuOperation { SL = 102, MenuStep = 2, ParentId = 1, MenuName = "Field-Force Dashboard", ControllerName = "Dashboard", ActionName = "FieldForceDashboard" },

                // -------- Step 2 (User Management) --------
                new MenuOperation { SL = 201, MenuStep = 2, ParentId = 2, MenuName = "Designation Entry", ControllerName = "Designation", ActionName = "DesignationList" },
                new MenuOperation { SL = 202, MenuStep = 2, ParentId = 2, MenuName = "User Entry", ControllerName = "AuthUser", ActionName = "UserList" },

                // -------- Step 2 (Hierarchy Management) --------
                new MenuOperation { SL = 301, MenuStep = 2, ParentId = 3, MenuName = "Geo Hierarchy" },
                new MenuOperation { SL = 302, MenuStep = 2, ParentId = 3, MenuName = "Office Hierarchy" },

                // -------- Step 3 (Geo Hierarchy) --------
                new MenuOperation { SL = 30101, MenuStep = 3, ParentId = 301, MenuName = "Division Setup", ControllerName = "GeoDivision", ActionName = "GeoDivisionList" },
                new MenuOperation { SL = 30102, MenuStep = 3, ParentId = 301, MenuName = "District Setup", ControllerName = "GeoDistrict", ActionName = "GeoDistrictList" },
                new MenuOperation { SL = 30103, MenuStep = 3, ParentId = 301, MenuName = "Thana Setup", ControllerName = "GeoThana", ActionName = "GeoThanaList" },

                // -------- Step 3 (Office Hierarchy) --------
                new MenuOperation { SL = 30201, MenuStep = 3, ParentId = 302, MenuName = "Divisional Office", ControllerName = "DivisionalOffice", ActionName = "DivisionalOfficeList" },
                new MenuOperation { SL = 30202, MenuStep = 3, ParentId = 302, MenuName = "Regional Office", ControllerName = "RegionalOffice", ActionName = "RegionalOfficeList" },
                new MenuOperation { SL = 30203, MenuStep = 3, ParentId = 302, MenuName = "Area Office", ControllerName = "AreaOffice", ActionName = "AreaOfficeList" },
                new MenuOperation { SL = 30204, MenuStep = 3, ParentId = 302, MenuName = "Area wise District Thana", ControllerName = "AreaWiseDistrictThana", ActionName = "AreaWiseDistrictThanaList" },

                // -------- Step 2 (Program Management) --------
                new MenuOperation { SL = 401, MenuStep = 2, ParentId = 4, MenuName = "Master Setup" },
                new MenuOperation { SL = 402, MenuStep = 2, ParentId = 4, MenuName = "Program Setup" },

                // -------- Step 3 (Program Master Setup) --------
                new MenuOperation { SL = 40101, MenuStep = 3, ParentId = 401, MenuName = "Donor", ControllerName = "Donor", ActionName = "DonorList" },
                new MenuOperation { SL = 40102, MenuStep = 3, ParentId = 401, MenuName = "Provider Group", ControllerName = "ProviderGroup", ActionName = "ProviderGroupList" },
                new MenuOperation { SL = 40103, MenuStep = 3, ParentId = 401, MenuName = "Provider Group Description", ControllerName = "ProviderGroupDescription", ActionName = "ProviderGroupDescriptionList" },
                new MenuOperation { SL = 40104, MenuStep = 3, ParentId = 401, MenuName = "Project Key Indicator", ControllerName = "ProjectKeyIndicator", ActionName = "ProjectKeyIndicatorList" },
                new MenuOperation { SL = 40105, MenuStep = 3, ParentId = 401, MenuName = "Network", ControllerName = "Network", ActionName = "NetworkList" },

                // -------- Step 3 (Program Setup) --------
                new MenuOperation { SL = 40201, MenuStep = 3, ParentId = 402, MenuName = "Program List", ControllerName = "ProgramManagement", ActionName = "ProgramList" },
                new MenuOperation { SL = 40202, MenuStep = 3, ParentId = 402, MenuName = "Program Wise Provider Tagging", ControllerName = "ProgramWiseProviderTagging", ActionName = "ProgramWiseProviderTaggingList" },

                // -------- Step 2 (Provider Management) --------
                new MenuOperation { SL = 501, MenuStep = 2, ParentId = 5, MenuName = "Provider Enrollment", ControllerName = "ProviderEnrollment", ActionName = "ProviderEnrollmentList" },

                // -------- Step 2 (Training Management) --------
                new MenuOperation { SL = 601, MenuStep = 2, ParentId = 6, MenuName = "Training Team", ControllerName = "TrainingTeam", ActionName = "TrainingTeamList" },
                new MenuOperation { SL = 602, MenuStep = 2, ParentId = 6, MenuName = "Training", ControllerName = "Training", ActionName = "TrainingList" },
                new MenuOperation { SL = 603, MenuStep = 2, ParentId = 6, MenuName = "Provider Training", ControllerName = "ProviderTraining", ActionName = "ProviderTrainingList" },

                // -------- Step 2 (Inventory Management) --------
                new MenuOperation { SL = 701, MenuStep = 2, ParentId = 7, MenuName = "Master" },
                new MenuOperation { SL = 702, MenuStep = 2, ParentId = 7, MenuName = "Stock Management" },

                // -------- Step 3 (Inventory Master) --------
                new MenuOperation { SL = 70101, MenuStep = 3, ParentId = 701, MenuName = "UOM", ControllerName = "UOM", ActionName = "UOMList" },
                new MenuOperation { SL = 70102, MenuStep = 3, ParentId = 701, MenuName = "Product Category", ControllerName = "ProductCategory", ActionName = "ProductCategoryList" },
                new MenuOperation { SL = 70103, MenuStep = 3, ParentId = 701, MenuName = "Product Type", ControllerName = "ProductType", ActionName = "ProductTypeList" },
                new MenuOperation { SL = 70104, MenuStep = 3, ParentId = 701, MenuName = "Product", ControllerName = "Product", ActionName = "ProductList" },

                // -------- Step 3 (Stock Management) --------
                new MenuOperation { SL = 70201, MenuStep = 3, ParentId = 702, MenuName = "Stock In", ControllerName = "StockIn", ActionName = "StockInList" },
                new MenuOperation { SL = 70202, MenuStep = 3, ParentId = 702, MenuName = "Stock In Approval", ControllerName = "StockInApproval", ActionName = "StockInApprovalList" },
                new MenuOperation { SL = 70203, MenuStep = 3, ParentId = 702, MenuName = "PO / FO Wise Allocation", ControllerName = "StockPoFoWiseAllocation", ActionName = "StockPoFOWiseAllocationList" },

                // -------- Step 2 (Material Management) --------
                new MenuOperation { SL = 801, MenuStep = 2, ParentId = 8, MenuName = "Material Master Setup", ControllerName = "Material", ActionName = "MaterialMasterList" },
                new MenuOperation { SL = 802, MenuStep = 2, ParentId = 8, MenuName = "Area Wise Material Receive", ControllerName = "Material", ActionName = "AreaMaterialReceiveList" },
                new MenuOperation { SL = 803, MenuStep = 2, ParentId = 8, MenuName = "Field-Force Wise Material Allocation", ControllerName = "Material", ActionName = "FieldForceMaterialAllocationList" },

                // -------- Step 2 (Checklist Management) --------
                new MenuOperation { SL = 901, MenuStep = 2, ParentId = 9, MenuName = "Question Bank Setup", ControllerName = "ChecklistQuestionBank", ActionName = "QuestionList" },
                new MenuOperation { SL = 902, MenuStep = 2, ParentId = 9, MenuName = "Checklist Set List", ControllerName = "ChecklistSet", ActionName = "ChecklistSetList" },
                new MenuOperation { SL = 903, MenuStep = 2, ParentId = 9, MenuName = "Program Wise Checklist", ControllerName = "ChecklistAssignment", ActionName = "ChecklistAssignmentList" },
                new MenuOperation { SL = 904, MenuStep = 2, ParentId = 9, MenuName = "Checklist Response Report", ControllerName = "ChecklistResponseReport", ActionName = "ChecklistResponseReportList" },
            };
        }
    }
}
