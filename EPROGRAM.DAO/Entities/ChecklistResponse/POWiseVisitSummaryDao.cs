namespace EPROGRAM.DAO.Entities.ChecklistResponse
{
    public class POWiseVisitSummaryDao
    {
        public string POCode { get; set; } = string.Empty;
        public string POName { get; set; } = string.Empty;

        public int BSP_TotalProvider { get; set; }
        public int BSP_ProviderVisited { get; set; }
        public int BSP_TotalVisit { get; set; }
        public int BSP_RepeatedVisit { get; set; }
        public int BSP_NonVisited { get; set; }

        public int GSP_TotalProvider { get; set; }
        public int GSP_ProviderVisited { get; set; }
        public int GSP_TotalVisit { get; set; }
        public int GSP_RepeatedVisit { get; set; }
        public int GSP_NonVisited { get; set; }

        public int PSP_TotalProvider { get; set; }
        public int PSP_ProviderVisited { get; set; }
        public int PSP_TotalVisit { get; set; }
        public int PSP_RepeatedVisit { get; set; }
        public int PSP_NonVisited { get; set; }

        public int RSP_TotalProvider { get; set; }
        public int RSP_ProviderVisited { get; set; }
        public int RSP_TotalVisit { get; set; }
        public int RSP_RepeatedVisit { get; set; }
        public int RSP_NonVisited { get; set; }

        public int MMS_TotalProvider { get; set; }
        public int MMS_ProviderVisited { get; set; }
        public int MMS_TotalVisit { get; set; }
        public int MMS_RepeatedVisit { get; set; }
        public int MMS_NonVisited { get; set; }

        public int VSP_TotalProvider { get; set; }
        public int VSP_ProviderVisited { get; set; }
        public int VSP_TotalVisit { get; set; }
        public int VSP_RepeatedVisit { get; set; }
        public int VSP_NonVisited { get; set; }
    }
}
