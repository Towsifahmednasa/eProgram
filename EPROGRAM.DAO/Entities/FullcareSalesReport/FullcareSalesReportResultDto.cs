using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.FullcareSalesReport
{
    public class FullcareSalesReportResultDto
    {
        public FullcareSalesReportFilterDao Filter { get; set; } = new FullcareSalesReportFilterDao();
        public List<FullcareSalesDivisionSummaryDao> DivisionSummaries { get; set; } = new List<FullcareSalesDivisionSummaryDao>();
        public FullcareSalesCoverageDao Coverage { get; set; } = new FullcareSalesCoverageDao();
        public List<FullcareSalesOutletPerformanceDao> OutletPerformances { get; set; } = new List<FullcareSalesOutletPerformanceDao>();
        public List<FullcareSalesUpazilaPerformanceDao> UpazilaPerformances { get; set; } = new List<FullcareSalesUpazilaPerformanceDao>();
        
        // Calculated Totals
        public int NationalDivisionTotalVolume { get; set; }
        public int NationalOutletTotalOutlets { get; set; }
        public int NationalOutletTotalEffectiveCall { get; set; }
        public int NationalOutletTotalVolumeSold { get; set; }
        public int TotalUpazilaBlueStar { get; set; }
        public int TotalUpazilaGreenStar { get; set; }
        public int TotalUpazilaOthers { get; set; }
        public int GrandTotalUpazilaVolume { get; set; }
    }
}
