using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.DAO.Entities.Provider;

namespace EPROGRAM.DAL.Repositories.Provider
{
    public class ProviderDropoutRequestRepository
    {
        public List<ProgramDDLDao> GetProgramDDL(int? loginUserId)
        {
            var programs = new List<ProgramDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? table = db.GetDataTable("sp_PM_UserWiseProgram_DDL", parameters);
                db.SqlConnectionClose();

                if (table == null)
                    return programs;

                foreach (DataRow row in table.Rows)
                {
                    programs.Add(new ProgramDDLDao
                    {
                        ProgramId = row.Table.Columns.Contains("ProgramId") && row["ProgramId"] != DBNull.Value
                            ? Convert.ToInt32(row["ProgramId"])
                            : 0,
                        ProgramName = row.Table.Columns.Contains("ProgramName") && row["ProgramName"] != DBNull.Value
                            ? Convert.ToString(row["ProgramName"]) ?? string.Empty
                            : string.Empty
                    });
                }

                return programs;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<DropoutReasonDDLDao> GetDropoutReasonDDL()
        {
            var reasons = new List<DropoutReasonDDLDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? table = db.GetDataTable("sp_Get_ProviderDropoutReason_DDL", new List<SqlParameter>());
                db.SqlConnectionClose();

                if (table == null)
                    return reasons;

                foreach (DataRow row in table.Rows)
                {
                    reasons.Add(new DropoutReasonDDLDao
                    {
                        DropoutReasonId = row.Table.Columns.Contains("DropoutReasonId") && row["DropoutReasonId"] != DBNull.Value
                            ? Convert.ToInt32(row["DropoutReasonId"])
                            : 0,
                        DropoutReasonName = row.Table.Columns.Contains("DropoutReasonName") && row["DropoutReasonName"] != DBNull.Value
                            ? Convert.ToString(row["DropoutReasonName"]) ?? string.Empty
                            : string.Empty
                    });
                }

                return reasons;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId)
        {
            return GetProgramWiseUserDropdown(programId, areaOfficeId, null);
        }

        public List<AuthUserDao> GetProgramWiseUserDropdown(int? programId, int? areaOfficeId, int? loginUserId)
        {
            var users = new List<AuthUserDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value)
                };

                DataTable? table = db.GetDataTable("sp_GetUserDropdownDropout", parameters);
                db.SqlConnectionClose();

                if (table == null)
                    return users;

                foreach (DataRow row in table.Rows)
                {
                    users.Add(new AuthUserDao
                    {
                        UserId = row.Table.Columns.Contains("UserId") && row["UserId"] != DBNull.Value
                            ? Convert.ToInt32(row["UserId"])
                            : 0,
                        UserName = row.Table.Columns.Contains("UserName") && row["UserName"] != DBNull.Value
                            ? Convert.ToString(row["UserName"]) ?? string.Empty
                            : string.Empty
                    });
                }

                return users;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public (List<ProviderMasterListDao> Rows, int Total) GetList(
            int? programId,
            int? userId,
            int? divisionalOfficeId,
            int? regionalOfficeId,
            int? areaOfficeId,
            int? divisionId,
            int? districtId,
            int? thanaId,
            string? approvalStatus,
            DateTime? fromDate,
            DateTime? toDate,
            int? loginUserId,
            int? dropoutReasonId = null)
        {
            var list = new List<ProviderMasterListDao>();
            int total = 0;

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@ProgramId", (object?)programId ?? DBNull.Value),
                    new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                    new SqlParameter("@DivisionalOfficeId", (object?)divisionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@RegionalOfficeId", (object?)regionalOfficeId ?? DBNull.Value),
                    new SqlParameter("@AreaOfficeId", (object?)areaOfficeId ?? DBNull.Value),
                    new SqlParameter("@DivisionId", (object?)divisionId ?? DBNull.Value),
                    new SqlParameter("@DistrictId", (object?)districtId ?? DBNull.Value),
                    new SqlParameter("@ThanaId", (object?)thanaId ?? DBNull.Value),
                    new SqlParameter("@ApprovalStatus", string.IsNullOrWhiteSpace(approvalStatus) ? DBNull.Value : approvalStatus.Trim()),
                    new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                    new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value),
                    new SqlParameter("@LoginUserId", (object?)loginUserId ?? DBNull.Value),
                    new SqlParameter("@DropoutReasonId", (object?)dropoutReasonId ?? DBNull.Value)
                };

                DataTable? dt = db.GetDataTable("sp_Provider_DropOut_List", parameters);
                db.SqlConnectionClose();

                if (dt == null || dt.Rows.Count == 0)
                    return (list, 0);

                if (dt.Columns.Contains("TotalCount"))
                    total = Convert.ToInt32(dt.Rows[0]["TotalCount"]);
                else
                    total = dt.Rows.Count;

                foreach (DataRow row in dt.Rows)
                    list.Add(MapRow(row));

                return (list, total);
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        private ProviderMasterListDao MapRow(DataRow row)
        {
            var wardOrMarket = row.Table.Columns.Contains("WardOrMarket")
                ? row.Field<string>("WardOrMarket")
                : row.Table.Columns.Contains("WardMarket")
                    ? row.Field<string>("WardMarket")
                    : row.Table.Columns.Contains("WardOrMarketName")
                        ? row.Field<string>("WardOrMarketName")
                        : null;

            var remark = row.Table.Columns.Contains("Remark")
                ? row.Field<string>("Remark")
                : row.Table.Columns.Contains("Remarks")
                    ? row.Field<string>("Remarks")
                    : null;

            int? dropoutRequestId = null;
            if (row.Table.Columns.Contains("DropoutRequestId"))
                dropoutRequestId = row.Field<int?>("DropoutRequestId");
            else if (row.Table.Columns.Contains("ProviderDropoutRequestId"))
                dropoutRequestId = row.Field<int?>("ProviderDropoutRequestId");
            else if (row.Table.Columns.Contains("DropOutRequestId"))
                dropoutRequestId = row.Field<int?>("DropOutRequestId");
            else if (row.Table.Columns.Contains("DropoutRequestID"))
                dropoutRequestId = row.Field<int?>("DropoutRequestID");

            return new ProviderMasterListDao
            {
                ProviderId = row.Field<int>("ProviderId"),
                ProviderCode = row.Field<string>("ProviderCode") ?? "",
                ProviderName = row.Field<string>("ProviderName") ?? "",
                MobileNo = row.Field<string>("MobileNo") ?? "",

                ProgramId = row.Table.Columns.Contains("ProgramId") ? row.Field<int?>("ProgramId") : null,
                ProgramName = row.Table.Columns.Contains("ProgramName") ? (row.Field<string>("ProgramName") ?? "") : "",

                BasicTrainingDate = row.Table.Columns.Contains("BasicTrainingDate")
                    ? row.Field<DateTime?>("BasicTrainingDate")
                    : null,
                GroupType = row.Table.Columns.Contains("GroupType") ? (row.Field<string>("GroupType") ?? "") : "",

                PresentAddress = row.Table.Columns.Contains("PresentAddress") ? (row.Field<string>("PresentAddress") ?? "") : "",
                TradeLicense = row.Table.Columns.Contains("TradeLicense") ? (row.Field<string>("TradeLicense") ?? "") : "",
                NID = row.Table.Columns.Contains("NID") ? (row.Field<string>("NID") ?? "") : "",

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

                AcademicQualificationName = row.Table.Columns.Contains("AcademicQualificationName")
                    ? (row.Field<string>("AcademicQualificationName") ?? "")
                    : "",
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
                DivisionalOfficeId = row.Table.Columns.Contains("DivisionalOfficeId")
                    ? row.Field<int?>("DivisionalOfficeId")
                    : null,
                RegionalOfficeId = row.Table.Columns.Contains("RegionalOfficeId")
                    ? row.Field<int?>("RegionalOfficeId")
                    : null,
                AreaOfficeId = row.Table.Columns.Contains("AreaOfficeId")
                    ? row.Field<int?>("AreaOfficeId")
                    : null,
                UserId = row.Table.Columns.Contains("UserId") ? row.Field<int?>("UserId") : null,
                UserName = row.Table.Columns.Contains("UserName") ? (row.Field<string>("UserName") ?? "") : "",

                WardOrMarket = wardOrMarket ?? "",
                Remark = remark ?? "",

                DropoutRequestId = dropoutRequestId,
                ApprovalStatus = row.Table.Columns.Contains("ApprovalStatus") ? GetApprovalStatus(row) : null,
                ApprovalStatusText = row.Table.Columns.Contains("ApprovalStatus")
                    ? (Convert.ToString(row["ApprovalStatus"]) ?? "")
                    : "",
                EffectiveDate = row.Table.Columns.Contains("EffectiveDate") ? row.Field<DateTime?>("EffectiveDate") : null,
                ActionAt = row.Table.Columns.Contains("ActionAt") ? row.Field<DateTime?>("ActionAt") : null,
                DropoutReasonId = row.Table.Columns.Contains("DropoutReasonId") && row["DropoutReasonId"] != DBNull.Value
                    ? Convert.ToInt32(row["DropoutReasonId"])
                    : null,
                DropoutReasonName = row.Table.Columns.Contains("DropoutReasonName")
                    ? (row.Field<string>("DropoutReasonName") ?? "")
                    : row.Table.Columns.Contains("Reason")
                        ? (row.Field<string>("Reason") ?? "")
                        : "",
                DropoutRequestBy = row.Table.Columns.Contains("DropoutRequestBy")
                    ? (row.Field<string>("DropoutRequestBy") ?? "")
                    : row.Table.Columns.Contains("RequestedBy")
                        ? (row.Field<string>("RequestedBy") ?? "")
                        : "",
                CreatedAt = row.Table.Columns.Contains("CreatedAt") ? row.Field<DateTime?>("CreatedAt") : null,
                Step1ApproverName = row.Table.Columns.Contains("Step1ApproverName") ? (row.Field<string>("Step1ApproverName") ?? "") : "",
                Step1ActionAt = row.Table.Columns.Contains("Step1ActionAt") ? row.Field<DateTime?>("Step1ActionAt") : null,
                Step2ApproverName = row.Table.Columns.Contains("Step2ApproverName") ? (row.Field<string>("Step2ApproverName") ?? "") : "",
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

        //public DataTable GetApproverDetails(int dropoutRequestId)
        //{
        //    var db = new DataAccessManager();
        //    db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

        //    try
        //    {
        //        var param = new List<SqlParameter>
        //        {
        //            new SqlParameter("@DropoutRequestId", dropoutRequestId)
        //        };

        //        DataTable? dt = db.GetDataTable2("sp_GET_Provider_Approver_By_ApproverUserId", param);
        //        db.SqlConnectionClose();

        //        return dt ?? new DataTable();
        //    }
        //    catch
        //    {
        //        db.SqlConnectionClose(true);
        //        throw;
        //    }
        //}
    }
}
