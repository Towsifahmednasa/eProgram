using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.Provider;
using EPROGRAM.DAO.Entities.Geo;
using EPROGRAM.DAO.Entities.ProgramManagement;

namespace EPROGRAM.DAL.Repositories.Provider
{
    public class ProviderReportRepository
    {
        private readonly ProviderMasterRepository _masterRepo;

        public ProviderReportRepository()
        {
            _masterRepo = new ProviderMasterRepository();
        }

        public (List<ProviderReportListDao> Rows, int Total) GetList(
            int? programId,
            int? thanaId,
            int? districtId,
            int? divisionId,
            DateTime? fromDate,
            DateTime? toDate,
            bool? isActive,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? loginUserId,
            int pageNo = 1,
            int pageSize = 10,
            bool isExport = false,
            string? searchText = null)
        {
            var list = new List<ProviderReportListDao>();
            int total = 0;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var param = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@IsActive", (object?)isActive ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value),
                    new SqlParameter("@PageNo", pageNo),
                    new SqlParameter("@PageSize", pageSize),
                    new SqlParameter("@IsExport", isExport),
                    new SqlParameter("@SearchText", (object?)searchText ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Provider_Report_GetList", param);
                if (dt == null || dt.Rows.Count == 0)
                {
                    db.SqlConnectionClose();
                    return (list, 0);
                }

                if (dt.Columns.Contains("TotalCount"))
                    total = Convert.ToInt32(dt.Rows[0]["TotalCount"]);
                else
                    total = dt.Rows.Count;

                foreach (DataRow row in dt.Rows)
                {
                    var item = MapRow(row);
                    list.Add(item);
                }

                db.SqlConnectionClose();
                return (list, total);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<ProgramDDLDao> GetProgramDDL(int? loginUserId)
        {
            return _masterRepo.GetProgramDDL(loginUserId);
        }

        public List<ProgramDDLDao> GetProgramProviderReportDDL()
        {
            var list = new List<ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_ProgramProviderRepor_DDL", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ProgramDDLDao
                    {
                        ProgramId = row.Table.Columns.Contains("ProgramId") && row["ProgramId"] != DBNull.Value
                            ? Convert.ToInt32(row["ProgramId"])
                            : 0,
                        ProgramName = row.Table.Columns.Contains("ProgramName") && row["ProgramName"] != DBNull.Value
                            ? Convert.ToString(row["ProgramName"]) ?? string.Empty
                            : string.Empty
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

        public List<AuthUserDao> GetUserProviderReportDDL()
        {
            var list = new List<AuthUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_GET_UserProviderRepor_DDL", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return list;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AuthUserDao
                    {
                        UserId = row.Table.Columns.Contains("UserId") && row["UserId"] != DBNull.Value
                            ? Convert.ToInt32(row["UserId"])
                            : 0,
                        UserName = row.Table.Columns.Contains("UserName") && row["UserName"] != DBNull.Value
                            ? Convert.ToString(row["UserName"]) ?? string.Empty
                            : string.Empty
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

        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId)
        {
            return _masterRepo.GetProgramWiseUserDropdown(programId, areaOfficeId, loginUserId);
        }

        public ProviderEnrollmentDropdownDao GetPermittedDropdowns(int? loginUserId)
        {
            return _masterRepo.GetPermittedDropdowns(loginUserId);
        }

        private ProviderReportListDao MapRow(DataRow row)
        {
            var wardOrMarket = row.Table.Columns.Contains("WardOrMarket")
                ? row.Field<string>("WardOrMarket")
                : row.Table.Columns.Contains("WardMarket")
                    ? row.Field<string>("WardMarket")
                    : row.Table.Columns.Contains("WardOrMarketName")
                        ? row.Field<string>("WardOrMarketName")
                        : null;

            var outlet = row.Table.Columns.Contains("Outlet")
                ? row.Field<string>("Outlet")
                : row.Table.Columns.Contains("OutletName")
                    ? row.Field<string>("OutletName")
                    : null;

            var remark = row.Table.Columns.Contains("Remark")
                ? row.Field<string>("Remark")
                : row.Table.Columns.Contains("Remarks")
                    ? row.Field<string>("Remarks")
                    : null;

            return new ProviderReportListDao
            {
                ProviderId = row.Table.Columns.Contains("ProviderId") ? row.Field<int>("ProviderId") : 0,
                ProviderCode = row.Table.Columns.Contains("ProviderCode") ? (row.Field<string>("ProviderCode") ?? "") : "",
                ProviderName = row.Table.Columns.Contains("ProviderName") ? (row.Field<string>("ProviderName") ?? "") : "",
                MobileNo = row.Table.Columns.Contains("MobileNo") ? (row.Field<string>("MobileNo") ?? "") : "",

                ProgramId = row.Table.Columns.Contains("ProgramId") ? row.Field<int?>("ProgramId") : null,
                ProgramName = row.Table.Columns.Contains("ProgramName") ? (row.Field<string>("ProgramName") ?? "") : "",
                AssignIn = row.Table.Columns.Contains("AssignIn") ? (row.Field<string>("AssignIn") ?? "") : "",
                AssignInUser = row.Table.Columns.Contains("AssignInUser") ? (row.Field<string>("AssignInUser") ?? "") : "",

                BasicTrainingDate = row.Table.Columns.Contains("BasicTrainingDate")
                    ? row.Field<DateTime?>("BasicTrainingDate")
                    : null,
                GroupType = row.Table.Columns.Contains("GroupType") ? (row.Field<string>("GroupType") ?? "") : "",

                PresentAddress = row.Table.Columns.Contains("PresentAddress") ? (row.Field<string>("PresentAddress") ?? "") : "",
                TradeLicense = row.Table.Columns.Contains("TradeLicense") ? (row.Field<string>("TradeLicense") ?? "") : "",
                NID = row.Table.Columns.Contains("NID") ? (row.Field<string>("NID") ?? "") : "",

                DoctorTypeId = row.Table.Columns.Contains("DoctorTypeId") ? row.Field<int?>("DoctorTypeId") : null,
                DoctorTypeName = row.Table.Columns.Contains("DoctorTypeName") ? (row.Field<string>("DoctorTypeName") ?? "") : "",

                IsTFOS = row.Table.Columns.Contains("IsTFOS") ? row.Field<bool?>("IsTFOS") : null,
                IsTrainingRequired = row.Table.Columns.Contains("IsTrainingRequired") ? row.Field<bool?>("IsTrainingRequired") : null,
                IsOGSB = row.Table.Columns.Contains("IsOGSB") ? row.Field<bool?>("IsOGSB") : null,

                FocalPersonName = row.Table.Columns.Contains("FocalPersonName") ? (row.Field<string>("FocalPersonName") ?? "") : "",
                FocalPersonMobileNo = row.Table.Columns.Contains("FocalPersonMobileNo") ? (row.Field<string>("FocalPersonMobileNo") ?? "") : "",

                InstituteNGOAddress = row.Table.Columns.Contains("InstituteNGOAddress") ? (row.Field<string>("InstituteNGOAddress") ?? "") : "",
                InstituteFocalPersonName = row.Table.Columns.Contains("InstituteFocalPersonName") ? (row.Field<string>("InstituteFocalPersonName") ?? "") : "",
                InstituteFocalPersonMobileNo = row.Table.Columns.Contains("InstituteFocalPersonMobileNo")
                    ? (row.Field<string>("InstituteFocalPersonMobileNo") ?? "")
                    : "",

                Gender = row.Table.Columns.Contains("Gender") ? (row.Field<string>("Gender") ?? "") : "",
                DateOfBirth = row.Table.Columns.Contains("DateOfBirth") ? row.Field<DateTime?>("DateOfBirth") : null,
                Email = row.Table.Columns.Contains("Email") ? (row.Field<string>("Email") ?? "") : "",
                MaritalStatus = row.Table.Columns.Contains("MaritalStatus") ? (row.Field<string>("MaritalStatus") ?? "") : "",
                DateOfMarriage = row.Table.Columns.Contains("DateOfMarriage") ? row.Field<DateTime?>("DateOfMarriage") : null,

                AcademicQualificationId = row.Table.Columns.Contains("AcademicQualificationId")
                    ? row.Field<int?>("AcademicQualificationId")
                    : null,
                AcademicQualificationName = row.Table.Columns.Contains("AcademicQualificationName")
                    ? (row.Field<string>("AcademicQualificationName") ?? "")
                    : "",
                ProfessionalQualificationId = row.Table.Columns.Contains("ProfessionalQualificationId")
                    ? row.Field<int?>("ProfessionalQualificationId")
                    : null,
                ProfessionalQualificationName = row.Table.Columns.Contains("ProfessionalQualificationName")
                    ? (row.Field<string>("ProfessionalQualificationName") ?? "")
                    : "",

                DivisionId = row.Table.Columns.Contains("DivisionId") ? row.Field<int?>("DivisionId") : null,
                DistrictId = row.Table.Columns.Contains("DistrictId") ? row.Field<int?>("DistrictId") : null,
                ThanaId = row.Table.Columns.Contains("ThanaId") ? row.Field<int?>("ThanaId") : null,
                UnionId = row.Table.Columns.Contains("UnionId") ? row.Field<int?>("UnionId") : null,

                DivisionName = row.Table.Columns.Contains("DivisionName") ? (row.Field<string>("DivisionName") ?? "") : "",
                DistrictName = row.Table.Columns.Contains("DistrictName") ? (row.Field<string>("DistrictName") ?? "") : "",
                ThanaName = row.Table.Columns.Contains("ThanaName") ? (row.Field<string>("ThanaName") ?? "") : "",
                UnionName = row.Table.Columns.Contains("UnionName") ? (row.Field<string>("UnionName") ?? "") : "",

                DivisionalOfficeName = row.Table.Columns.Contains("DivisionalOfficeName")
                    ? (row.Field<string>("DivisionalOfficeName") ?? "")
                    : "",
                RegionalOfficeName = row.Table.Columns.Contains("RegionalOfficeName")
                    ? (row.Field<string>("RegionalOfficeName") ?? "")
                    : "",
                AreaOfficeName = row.Table.Columns.Contains("AreaOfficeName") ? (row.Field<string>("AreaOfficeName") ?? "") : "",
                UserId = row.Table.Columns.Contains("UserId") ? row.Field<int?>("UserId") : null,
                UserName = row.Table.Columns.Contains("UserName") ? (row.Field<string>("UserName") ?? "") : "",

                Outlet = outlet ?? "",
                WardOrMarket = wardOrMarket ?? "",
                Remark = remark ?? "",
                ApprovalStatus = GetApprovalStatus(row),
                IsDropout = row.Table.Columns.Contains("IsDropout") && (row.Field<bool?>("IsDropout") ?? false),
                IsActive = row.Table.Columns.Contains("IsActive") && (row.Field<bool?>("IsActive") ?? false),
            };
        }

        private byte? GetApprovalStatus(DataRow row)
        {
            if (!row.Table.Columns.Contains("ApprovalStatus"))
                return null;

            var value = row["ApprovalStatus"];
            if (value == DBNull.Value)
                return null;

            if (value is byte b)
                return b;

            if (value is int i)
                return (byte)i;

            if (byte.TryParse(Convert.ToString(value), out var parsed))
                return parsed;

            return null;
        }
    }
}
