using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.StockIn;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.Repositories.StockIn
{
    public class StockInApprovalRepository
    {
        public List<StockInApprovalQueueItemDao> GetPendingList(int? status)
        {
            var list = new List<StockInApprovalQueueItemDao>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Status", status.HasValue ? (object)status.Value : DBNull.Value)
                };

                using var reader = db.GetSqlDataReader("sp_StockInApproval_GetPendingList", parameters);
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        var item = new StockInApprovalQueueItemDao
                        {
                            StockMasterId = Convert.ToInt32(reader["StockMasterId"]),
                            AreaOfficeId = reader["AreaOfficeId"] != DBNull.Value ? Convert.ToInt32(reader["AreaOfficeId"]) : 0,
                            AreaOfficeName = reader["AreaOfficeName"]?.ToString() ?? string.Empty,
                            ChallanNo = reader["ChallanNo"] != DBNull.Value ? reader["ChallanNo"].ToString() : null,
                            ChallanDate = reader["ChallanDate"] != DBNull.Value ? Convert.ToDateTime(reader["ChallanDate"]) : null,
                            StockInDate = reader["StockInDate"] != DBNull.Value ? Convert.ToDateTime(reader["StockInDate"]) : null,
                            Remarks = reader["Remarks"] != DBNull.Value ? reader["Remarks"].ToString() : null,
                            ApprovalStatus = reader["ApprovalStatus"] != DBNull.Value ? Convert.ToInt32(reader["ApprovalStatus"]) : 1,
                            ApprovalStatusText = reader["ApprovalStatusText"]?.ToString() ?? "Pending",
                            ApprovedBy = reader["ApprovedBy"] != DBNull.Value ? Convert.ToInt32(reader["ApprovedBy"]) : null,
                            ApprovedByName = reader["ApprovedByName"] != DBNull.Value ? reader["ApprovedByName"].ToString() : null,
                            ApprovalDate = reader["ApprovalDate"] != DBNull.Value ? Convert.ToDateTime(reader["ApprovalDate"]) : null,
                            ApprovalRemarks = reader["ApprovalRemarks"] != DBNull.Value ? reader["ApprovalRemarks"].ToString() : null,
                            EntryBy = reader["EntryBy"] != DBNull.Value ? Convert.ToInt32(reader["EntryBy"]) : null,
                            EntryByName = reader["EntryByName"] != DBNull.Value ? reader["EntryByName"].ToString() : null,
                            EntryDate = reader["EntryDate"] != DBNull.Value ? Convert.ToDateTime(reader["EntryDate"]) : null,
                            UpdateDate = reader["UpdateDate"] != DBNull.Value ? Convert.ToDateTime(reader["UpdateDate"]) : null,
                            TotalItems = reader["TotalItems"] != DBNull.Value ? Convert.ToInt32(reader["TotalItems"]) : 0,
                            TotalQty = reader["TotalQty"] != DBNull.Value ? Convert.ToDecimal(reader["TotalQty"]) : 0m,
                            TotalTransactionQty = reader["TotalTransactionQty"] != DBNull.Value ? Convert.ToDecimal(reader["TotalTransactionQty"]) : 0m
                        };
                        list.Add(item);
                    }
                }

                db.SqlConnectionClose();
                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public StockInApprovalDetailsResponseDao GetDetails(int stockMasterId)
        {
            var response = new StockInApprovalDetailsResponseDao();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@StockMasterId", stockMasterId)
                };

                using var reader = db.GetSqlDataReader("sp_StockInApproval_GetDetails", parameters);
                if (reader != null)
                {
                    // Dataset 1: Master
                    if (reader.Read())
                    {
                        response.Master = new StockInApprovalQueueItemDao
                        {
                            StockMasterId = Convert.ToInt32(reader["StockMasterId"]),
                            AreaOfficeId = reader["AreaOfficeId"] != DBNull.Value ? Convert.ToInt32(reader["AreaOfficeId"]) : 0,
                            AreaOfficeName = reader["AreaOfficeName"]?.ToString() ?? string.Empty,
                            ChallanNo = reader["ChallanNo"] != DBNull.Value ? reader["ChallanNo"].ToString() : null,
                            ChallanDate = reader["ChallanDate"] != DBNull.Value ? Convert.ToDateTime(reader["ChallanDate"]) : null,
                            StockInDate = reader["StockInDate"] != DBNull.Value ? Convert.ToDateTime(reader["StockInDate"]) : null,
                            Remarks = reader["Remarks"] != DBNull.Value ? reader["Remarks"].ToString() : null,
                            ApprovalStatus = reader["ApprovalStatus"] != DBNull.Value ? Convert.ToInt32(reader["ApprovalStatus"]) : 1,
                            ApprovalStatusText = reader["ApprovalStatusText"]?.ToString() ?? "Pending",
                            ApprovedBy = reader["ApprovedBy"] != DBNull.Value ? Convert.ToInt32(reader["ApprovedBy"]) : null,
                            ApprovedByName = reader["ApprovedByName"] != DBNull.Value ? reader["ApprovedByName"].ToString() : null,
                            ApprovalDate = reader["ApprovalDate"] != DBNull.Value ? Convert.ToDateTime(reader["ApprovalDate"]) : null,
                            ApprovalRemarks = reader["ApprovalRemarks"] != DBNull.Value ? reader["ApprovalRemarks"].ToString() : null,
                            EntryBy = reader["EntryBy"] != DBNull.Value ? Convert.ToInt32(reader["EntryBy"]) : null,
                            EntryByName = reader["EntryByName"] != DBNull.Value ? reader["EntryByName"].ToString() : null,
                            EntryDate = reader["EntryDate"] != DBNull.Value ? Convert.ToDateTime(reader["EntryDate"]) : null,
                            UpdateDate = reader["UpdateDate"] != DBNull.Value ? Convert.ToDateTime(reader["UpdateDate"]) : null
                        };
                    }

                    // Dataset 2: Details
                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            var detail = new StockInApprovalDetailItemDao
                            {
                                StockDetailId = Convert.ToInt32(reader["StockDetailId"]),
                                StockMasterId = Convert.ToInt32(reader["StockMasterId"]),
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                ProductName = reader["ProductName"]?.ToString() ?? string.Empty,
                                ProductCode = reader["ProductCode"]?.ToString() ?? string.Empty,
                                SAPProductCode = reader["SAPProductCode"]?.ToString() ?? string.Empty,
                                UOMName = reader["UOMName"]?.ToString() ?? string.Empty,
                                Qty = reader["Qty"] != DBNull.Value ? Convert.ToDecimal(reader["Qty"]) : 0m,
                                TransactionQty = reader["TransactionQty"] != DBNull.Value ? Convert.ToDecimal(reader["TransactionQty"]) : 0m
                            };
                            response.Details.Add(detail);
                        }
                    }

                    response.Master.TotalItems = response.Details.Count;
                    decimal sumQty = 0;
                    decimal sumTxQty = 0;
                    foreach (var d in response.Details)
                    {
                        sumQty += d.Qty;
                        sumTxQty += d.TransactionQty;
                    }
                    response.Master.TotalQty = sumQty;
                    response.Master.TotalTransactionQty = sumTxQty;
                }

                db.SqlConnectionClose();
                return response;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public (bool Success, string Message) ProcessAction(int stockMasterId, int userId, string action, string? remarks)
        {
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@StockMasterId", stockMasterId),
                    new SqlParameter("@ApprovedBy", userId),
                    new SqlParameter("@Action", action),
                    new SqlParameter("@ApprovalRemarks", (object?)remarks ?? DBNull.Value)
                };

                using var reader = db.GetSqlDataReader("sp_StockInApproval_Process", parameters);
                bool success = false;
                string message = string.Empty;

                if (reader != null && reader.Read())
                {
                    success = reader["Success"] != DBNull.Value && Convert.ToInt32(reader["Success"]) == 1;
                    message = reader["Message"]?.ToString() ?? string.Empty;
                }

                db.SqlConnectionClose();
                return (success, message);
            }
            catch (Exception ex)
            {
                db.SqlConnectionClose(true);
                return (false, ex.Message);
            }
        }
    }
}
