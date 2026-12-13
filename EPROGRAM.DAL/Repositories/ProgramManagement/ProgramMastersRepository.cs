using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EPROGRAM.DAL.DataAccess;

namespace EPROGRAM.DAL.Repositories.ProgramManagement
{
    public class ProgramMastersRepository
    {
        public DataTable GetDonors()
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
            try
            {
                DataTable? dt = db.GetDataTable("SELECT DonorId, DonorName, IsActive FROM tbl_PM_Donor WHERE IsActive = 1 ORDER BY DonorName", null);
                db.SqlConnectionClose();
                return dt ?? new DataTable();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public DataTable GetProviderGroups()
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
            try
            {
                DataTable? dt = db.GetDataTable("SELECT ProviderGroupId, ProviderGroupName, IsActive FROM tbl_PM_ProviderGroup WHERE IsActive = 1 ORDER BY ProviderGroupName", null);
                db.SqlConnectionClose();
                return dt ?? new DataTable();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public DataTable GetProviderGroupDescriptions()
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
            try
            {
                DataTable? dt = db.GetDataTable("SELECT ProviderGroupDescriptionId, ProviderGroupDescriptionName, IsActive FROM tbl_PM_ProviderGroupDescription WHERE IsActive = 1 ORDER BY ProviderGroupDescriptionName", null);
                db.SqlConnectionClose();
                return dt ?? new DataTable();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public DataTable GetKeyIndicators()
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
            try
            {
                DataTable? dt = db.GetDataTable("SELECT ProjectKeyIndicatorId, IndicatorName, IsActive FROM tbl_PM_ProjectKeyIndicator WHERE IsActive = 1 ORDER BY IndicatorName", null);
                db.SqlConnectionClose();
                return dt ?? new DataTable();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public DataTable GetDocumentTypes()
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);
            try
            {
                DataTable? dt = db.GetDataTable("SELECT DocumentTypeId, DocumentTypeName, IsActive FROM tbl_PM_DocumentType WHERE IsActive = 1 ORDER BY DocumentTypeName", null);
                db.SqlConnectionClose();
                return dt ?? new DataTable();
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }
    }
}
