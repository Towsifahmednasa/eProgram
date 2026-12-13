using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.EdmsReport;
using EPROGRAM.DAL.Repositories.EdmsReport;
using EPROGRAM.DAO.Entities.EdmsReport;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.EdmsReport
{
    public class EdmsSummaryReportService : IEdmsSummaryReport
    {
        private static readonly int[] AllowedPageSizes = { 10, 20, 50, 100 };
        private readonly EdmsSummaryReportRepository _repository;

        public EdmsSummaryReportService(EdmsSummaryReportRepository repository)
        {
            _repository = repository;
        }

        public BaseResponse GetDetailsReport(EdmsReportFilterDao filter, int? loginUserId = null)
        {
            filter ??= new EdmsReportFilterDao();
            filter.FromDate = filter.FromDate?.Date;
            filter.ToDate = filter.ToDate?.Date;
            filter.Division = (filter.Division ?? string.Empty).Trim();
            filter.District = (filter.District ?? string.Empty).Trim();
            filter.Thana = (filter.Thana ?? string.Empty).Trim();
            filter.SearchText = (filter.SearchText ?? string.Empty).Trim();
            filter.PageNumber = Math.Max(1, filter.PageNumber);
            if (!filter.IsExport)
            {
                filter.PageSize = Array.IndexOf(AllowedPageSizes, filter.PageSize) >= 0 ? filter.PageSize : 10;
            }

            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate.Value > filter.ToDate.Value)
                return Response.Fail("From Date cannot be greater than To Date.");

            try
            {
                var (rows, total) = _repository.GetProviderReportDetailList(filter, loginUserId);

                return Response.Ok(new
                {
                    Items = rows,
                    TotalCount = total,
                    filter.PageNumber,
                    filter.PageSize
                });
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider report detail: " + ex.Message);
            }
        }

        public BaseResponse GetSummaryReport(EdmsReportFilterDao filter)
        {
            filter ??= new EdmsReportFilterDao();
            filter.FromDate = filter.FromDate?.Date;
            filter.ToDate = filter.ToDate?.Date;
            filter.Division = (filter.Division ?? string.Empty).Trim();
            filter.District = (filter.District ?? string.Empty).Trim();
            filter.Thana = (filter.Thana ?? string.Empty).Trim();
            filter.SearchText = (filter.SearchText ?? string.Empty).Trim();
            filter.PageNumber = Math.Max(1, filter.PageNumber);
            if (!filter.IsExport)
            {
                filter.PageSize = Array.IndexOf(AllowedPageSizes, filter.PageSize) >= 0 ? filter.PageSize : 10;
            }

            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate.Value > filter.ToDate.Value)
                return Response.Fail("From Date cannot be greater than To Date.");

            try
            {
                var rawList = _repository.GetSummaryRawList(filter);

                if (!string.IsNullOrWhiteSpace(filter.SearchText))
                {
                    string search = filter.SearchText.ToLower();
                    rawList = rawList.Where(x =>
                        (x.SalesOffice?.ToLower().Contains(search) ?? false) ||
                        (x.Name?.ToLower().Contains(search) ?? false) ||
                        (x.Thana?.ToLower().Contains(search) ?? false) ||
                        (x.Market?.ToLower().Contains(search) ?? false) ||
                        (x.Outlet?.ToLower().Contains(search) ?? false) ||
                        (x.OutletMobile?.ToLower().Contains(search) ?? false) ||
                        (x.Code?.ToLower().Contains(search) ?? false) ||
                        (x.Product?.ToLower().Contains(search) ?? false) ||
                        (x.ProductCode?.ToLower().Contains(search) ?? false)
                    ).ToList();
                }

                // 1. Single-pass extraction of distinct products & grand totals
                var productSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var columnGrandTotals = new Dictionary<string, ProductValueVolumeDto>(StringComparer.OrdinalIgnoreCase);
                decimal overallGrandTotalVolume = 0m;
                decimal overallGrandTotalValue = 0m;

                // Group rows by provider Code (fast string key)
                var providerGroups = new Dictionary<string, List<EdmsSummaryRawRowDao>>(StringComparer.OrdinalIgnoreCase);
                var providerMeta = new Dictionary<string, (string SalesOffice, string Name, string Thana, string Market, string Outlet, string OutletMobile, string Code)>(StringComparer.OrdinalIgnoreCase);

                foreach (var row in rawList)
                {
                    string prod = string.IsNullOrWhiteSpace(row.Product) ? "Other Product" : row.Product;
                    if (productSet.Add(prod))
                    {
                        columnGrandTotals[prod] = new ProductValueVolumeDto { Volume = 0m, Value = 0m };
                    }

                    columnGrandTotals[prod].Volume += row.TotalVolume;
                    columnGrandTotals[prod].Value += row.TotalValue;
                    overallGrandTotalVolume += row.TotalVolume;
                    overallGrandTotalValue += row.TotalValue;

                    string providerKey = string.IsNullOrWhiteSpace(row.Code) || row.Code == "N/A"
                        ? ("NA_" + (row.Name ?? string.Empty))
                        : row.Code;

                    if (!providerGroups.TryGetValue(providerKey, out var list))
                    {
                        list = new List<EdmsSummaryRawRowDao>();
                        providerGroups[providerKey] = list;
                        providerMeta[providerKey] = (
                            SalesOffice: row.SalesOffice ?? string.Empty,
                            Name: row.Name ?? "N/A",
                            Thana: row.Thana ?? string.Empty,
                            Market: row.Market ?? string.Empty,
                            Outlet: row.Outlet ?? string.Empty,
                            OutletMobile: row.OutletMobile ?? string.Empty,
                            Code: row.Code ?? "N/A"
                        );
                    }
                    list.Add(row);
                }

                var distinctProducts = productSet
                    .Where(x => !string.Equals(x, "Pharma", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(x => x)
                    .ToList();

                if (!columnGrandTotals.ContainsKey("Pharma"))
                {
                    columnGrandTotals["Pharma"] = new ProductValueVolumeDto { Volume = 0m, Value = 0m };
                }

                // Sort providers alphabetically by SalesOffice, Name, then Code
                var sortedKeys = providerGroups.Keys
                    .OrderBy(k => providerMeta[k].SalesOffice)
                    .ThenBy(k => providerMeta[k].Name)
                    .ThenBy(k => providerMeta[k].Code)
                    .ToList();

                int totalCount = sortedKeys.Count;
                var pagedKeys = filter.IsExport
                    ? sortedKeys
                    : sortedKeys
                        .Skip((filter.PageNumber - 1) * filter.PageSize)
                        .Take(filter.PageSize)
                        .ToList();

                // Only build ProductValues dictionary for the PAGED rows (e.g. 10 rows)!
                var pagedRows = new List<EdmsSummaryMatrixRowDto>(pagedKeys.Count);
                foreach (var key in pagedKeys)
                {
                    var items = providerGroups[key];
                    var meta = providerMeta[key];
                    var matrixRow = new EdmsSummaryMatrixRowDto
                    {
                        SalesOffice = meta.SalesOffice,
                        Name = meta.Name,
                        Thana = meta.Thana,
                        Market = meta.Market,
                        Outlet = meta.Outlet,
                        OutletMobile = meta.OutletMobile,
                        Code = meta.Code
                    };

                    decimal rowTotalVol = 0m;
                    decimal rowTotalVal = 0m;

                    // Initialize all products with 0
                    foreach (var p in distinctProducts)
                    {
                        matrixRow.ProductValues[p] = new ProductValueVolumeDto { Volume = 0m, Value = 0m };
                    }
                    // Also ensure Pharma key exists in ProductValues
                    matrixRow.ProductValues["Pharma"] = new ProductValueVolumeDto { Volume = 0m, Value = 0m };

                    foreach (var itm in items)
                    {
                        string p = string.IsNullOrWhiteSpace(itm.Product) ? "Other Product" : itm.Product;
                        if (matrixRow.ProductValues.TryGetValue(p, out var dto))
                        {
                            dto.Volume += itm.TotalVolume;
                            dto.Value += itm.TotalValue;
                        }
                        rowTotalVol += itm.TotalVolume;
                        rowTotalVal += itm.TotalValue;
                    }

                    decimal rowHoldingVal = 0m;
                    foreach (var p in distinctProducts)
                    {
                        if (matrixRow.ProductValues.TryGetValue(p, out var dto))
                        {
                            rowHoldingVal += dto.Value;
                        }
                    }
                    matrixRow.HoldingProductValue = rowHoldingVal;
                    matrixRow.ElProductValue = 0m;
                    matrixRow.TotalRowVolume = rowTotalVol;
                    matrixRow.TotalRowValue = rowTotalVal;
                    pagedRows.Add(matrixRow);
                }

                decimal grandTotalHoldingProductValue = 0m;
                foreach (var p in distinctProducts)
                {
                    if (columnGrandTotals.TryGetValue(p, out var dto))
                    {
                        grandTotalHoldingProductValue += dto.Value;
                    }
                }

                return Response.Ok(new
                {
                    Products = distinctProducts,
                    Items = pagedRows,
                    TotalCount = totalCount,
                    filter.PageNumber,
                    filter.PageSize,
                    ColumnGrandTotals = columnGrandTotals,
                    GrandTotalHoldingProductValue = grandTotalHoldingProductValue,
                    GrandTotalElProductValue = 0m,
                    OverallGrandTotalVolume = overallGrandTotalVolume,
                    OverallGrandTotalValue = overallGrandTotalValue
                });
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load EDMS summary report: " + ex.Message);
            }
        }

        public BaseResponse GetDivisions()
        {
            try
            {
                var list = _repository.GetDivisions();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load divisions: " + ex.Message);
            }
        }

        public BaseResponse GetDistricts(string? division)
        {
            try
            {
                var list = _repository.GetDistricts(division);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load districts: " + ex.Message);
            }
        }

        public BaseResponse GetThanas(string? district)
        {
            try
            {
                var list = _repository.GetThanas(district);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load thanas: " + ex.Message);
            }
        }

        public BaseResponse GetPrograms()
        {
            try
            {
                var list = _repository.GetPrograms();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load programs: " + ex.Message);
            }
        }

        public BaseResponse GetProgramOfficers()
        {
            try
            {
                var list = _repository.GetProgramOfficers();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load program officers: " + ex.Message);
            }
        }

        public BaseResponse GetProviderSummaryReport(EdmsReportFilterDao filter, int? loginUserId = null)
        {
            filter ??= new EdmsReportFilterDao();
            filter.FromDate = filter.FromDate?.Date;
            filter.ToDate = filter.ToDate?.Date;
            filter.Division = (filter.Division ?? string.Empty).Trim();
            filter.District = (filter.District ?? string.Empty).Trim();
            filter.Thana = (filter.Thana ?? string.Empty).Trim();
            filter.SearchText = (filter.SearchText ?? string.Empty).Trim();
            filter.PageNumber = Math.Max(1, filter.PageNumber);
            if (!filter.IsExport)
            {
                filter.PageSize = Array.IndexOf(AllowedPageSizes, filter.PageSize) >= 0 ? filter.PageSize : 10;
            }

            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate.Value > filter.ToDate.Value)
                return Response.Fail("From Date cannot be greater than To Date.");

            try
            {
                var (rows, total) = _repository.GetProviderSummaryList(filter, loginUserId);
                return Response.Ok(new
                {
                    Items = rows,
                    TotalCount = total,
                    filter.PageNumber,
                    filter.PageSize
                });
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load provider summary report: " + ex.Message);
            }
        }
    }
}
