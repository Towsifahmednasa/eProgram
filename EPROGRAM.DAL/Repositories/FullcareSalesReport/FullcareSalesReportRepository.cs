using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAO.Entities.FullcareSalesReport;

namespace EPROGRAM.DAL.Repositories.FullcareSalesReport
{
    public class FullcareSalesReportRepository
    {
        public FullcareSalesReportResultDto GetReportData(FullcareSalesReportFilterDao filter)
        {
            var result = new FullcareSalesReportResultDto
            {
                Filter = filter
            };

            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", SqlDbType.Date) { Value = (object?)filter.FromDate?.Date ?? DBNull.Value },
                    new SqlParameter("@ToDate", SqlDbType.Date) { Value = (object?)filter.ToDate?.Date ?? DBNull.Value },
                    new SqlParameter("@Product", SqlDbType.NVarChar, 250) { Value = string.IsNullOrWhiteSpace(filter.Product) ? "FullCare - SMC" : (object)filter.Product.Trim() }
                };

                DataSet? ds = db.GetDataSet("sp_FullcareSalesReport_GetData", parameters, true);

                if (ds != null && ds.Tables.Count > 0)
                {
                    // Table 0: Division Summary
                    if (ds.Tables.Count > 0 && ds.Tables[0] != null)
                    {
                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            result.DivisionSummaries.Add(new FullcareSalesDivisionSummaryDao
                            {
                                DivisionName = row["DivisionName"] != DBNull.Value ? row["DivisionName"].ToString()?.Trim() ?? string.Empty : string.Empty,
                                TotalVolume = row["TotalVolume"] != DBNull.Value ? Convert.ToInt32(row["TotalVolume"]) : 0
                            });
                        }
                        result.NationalDivisionTotalVolume = result.DivisionSummaries.Sum(d => d.TotalVolume);
                    }

                    // Table 1: Coverage
                    if (ds.Tables.Count > 1 && ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
                    {
                        DataRow covRow = ds.Tables[1].Rows[0];
                        result.Coverage = new FullcareSalesCoverageDao
                        {
                            DistrictCovered = covRow["DistrictCovered"] != DBNull.Value ? Convert.ToInt32(covRow["DistrictCovered"]) : 0,
                            UpazilaThanaCovered = covRow["UpazilaThanaCovered"] != DBNull.Value ? Convert.ToInt32(covRow["UpazilaThanaCovered"]) : 0
                        };
                    }

                    // Table 2: Outlet Performance
                    if (ds.Tables.Count > 2 && ds.Tables[2] != null)
                    {
                        foreach (DataRow row in ds.Tables[2].Rows)
                        {
                            result.OutletPerformances.Add(new FullcareSalesOutletPerformanceDao
                            {
                                OutletType = row["OutletType"] != DBNull.Value ? row["OutletType"].ToString()?.Trim() ?? string.Empty : string.Empty,
                                Outlets = row["Outlets"] != DBNull.Value ? Convert.ToInt32(row["Outlets"]) : 0,
                                EffectiveCall = row["EffectiveCall"] != DBNull.Value ? Convert.ToInt32(row["EffectiveCall"]) : 0,
                                VolumeSold = row["VolumeSold"] != DBNull.Value ? Convert.ToInt32(row["VolumeSold"]) : 0
                            });
                        }
                        result.NationalOutletTotalOutlets = result.OutletPerformances.Sum(o => o.Outlets);
                        result.NationalOutletTotalEffectiveCall = result.OutletPerformances.Sum(o => o.EffectiveCall);
                        result.NationalOutletTotalVolumeSold = result.OutletPerformances.Sum(o => o.VolumeSold);
                    }

                    // Table 3: Upazila Performance
                    if (ds.Tables.Count > 3 && ds.Tables[3] != null)
                    {
                        foreach (DataRow row in ds.Tables[3].Rows)
                        {
                            result.UpazilaPerformances.Add(new FullcareSalesUpazilaPerformanceDao
                            {
                                SL = row["SL"] != DBNull.Value ? Convert.ToInt64(row["SL"]) : 0,
                                Division = row["Division"] != DBNull.Value ? row["Division"].ToString()?.Trim() ?? string.Empty : string.Empty,
                                District = row["District"] != DBNull.Value ? row["District"].ToString()?.Trim() ?? string.Empty : string.Empty,
                                Upazila = row["Upazila"] != DBNull.Value ? row["Upazila"].ToString()?.Trim() ?? string.Empty : string.Empty,
                                BlueStar = row["BlueStar"] != DBNull.Value ? Convert.ToInt32(row["BlueStar"]) : 0,
                                GreenStar = row["GreenStar"] != DBNull.Value ? Convert.ToInt32(row["GreenStar"]) : 0,
                                Others = row["Others"] != DBNull.Value ? Convert.ToInt32(row["Others"]) : 0,
                                TotalVolume = row["TotalVolume"] != DBNull.Value ? Convert.ToInt32(row["TotalVolume"]) : 0
                            });
                        }
                        result.TotalUpazilaBlueStar = result.UpazilaPerformances.Sum(u => u.BlueStar);
                        result.TotalUpazilaGreenStar = result.UpazilaPerformances.Sum(u => u.GreenStar);
                        result.TotalUpazilaOthers = result.UpazilaPerformances.Sum(u => u.Others);
                        result.GrandTotalUpazilaVolume = result.UpazilaPerformances.Sum(u => u.TotalVolume);
                    }
                }

                db.SqlConnectionClose();
                return result;
            }
            catch
            {
                db.SqlConnectionClose(true);
                throw;
            }
        }

        public List<string> GetProducts()
        {
            var list = new List<string>();
            var db = new DataAccessManager();
            db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

            try
            {
                DataTable? dt = db.GetDataTable("sp_FullcareSalesReport_GetProducts");
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["ProductName"] != DBNull.Value)
                        {
                            string val = row["ProductName"].ToString()?.Trim() ?? string.Empty;
                            if (!string.IsNullOrEmpty(val))
                                list.Add(val);
                        }
                    }
                }

                if (list.Count == 0)
                {
                    list.Add("FullCare - SMC");
                    list.Add("FullCare");
                }

                db.SqlConnectionClose();
                return list;
            }
            catch
            {
                db.SqlConnectionClose(true);
                return new List<string> { "FullCare - SMC", "FullCare" };
            }
        }
    }
}
