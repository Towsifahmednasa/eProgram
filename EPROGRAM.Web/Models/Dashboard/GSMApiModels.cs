using System.Text.Json.Serialization;

namespace EPROGRAM.Web.Models.Dashboard
{
    public class GSMTokenIssueResponse
    {
        [JsonPropertyName("data")]
        public GSMTokenData Data { get; set; } = new();
    }

    public class GSMTokenData
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }
    }

    public class GSMNgoSalesSummaryResponse
    {
        [JsonPropertyName("data")]
        public List<GSMNgoSalesSummaryRow> Data { get; set; } = new();
    }

    public class GSMNgoSalesSummaryRow
    {
        [JsonPropertyName("organization")]
        public string Organization { get; set; } = string.Empty;

        [JsonPropertyName("total_upazilas")]
        public int TotalUpazilas { get; set; }

        [JsonPropertyName("total_gsms")]
        public int TotalGsms { get; set; }

        [JsonPropertyName("total_sales")]
        public decimal TotalSales { get; set; }

        [JsonPropertyName("per_upazila_sales")]
        public decimal PerUpazilaSales { get; set; }
    }

    public class GSMProductVolumeResponse
    {
        [JsonPropertyName("data")]
        public List<GSMProductVolumeRow> Data { get; set; } = new();
    }

    public class GSMProductVolumeRow
    {
        [JsonPropertyName("product_name")]
        public string ProductName { get; set; } = string.Empty;

        [JsonPropertyName("unit")]
        public string Unit { get; set; } = string.Empty;

        [JsonPropertyName("sales_qty")]
        public decimal SalesQty { get; set; }

        [JsonPropertyName("sales_value")]
        public decimal SalesValue { get; set; }
    }

    public class GSMStaffSummaryResponse
    {
        [JsonPropertyName("data")]
        public List<GSMStaffSummaryRow> Data { get; set; } = new();
    }

    public class GSMStaffSummaryRow
    {
        [JsonPropertyName("designation")]
        public string Designation { get; set; } = string.Empty;

        [JsonPropertyName("total")]
        public int Total { get; set; }

        [JsonPropertyName("male")]
        public int Male { get; set; }

        [JsonPropertyName("female")]
        public int Female { get; set; }
    }

    public class GSMExecutiveSummaryResponse
    {
        [JsonPropertyName("data")]
        public GSMExecutiveSummaryData Data { get; set; } = new();
    }

    public class GSMExecutiveSummaryData
    {
        [JsonPropertyName("mwra")]
        public decimal Mwra { get; set; }

        [JsonPropertyName("pw_service_received")]
        public decimal PwServiceReceived { get; set; }

        [JsonPropertyName("adolescent_sessions")]
        public decimal AdolescentSessions { get; set; }

        [JsonPropertyName("adolescent_participants")]
        public decimal AdolescentParticipants { get; set; }

        [JsonPropertyName("boys")]
        public decimal Boys { get; set; }

        [JsonPropertyName("girls")]
        public decimal Girls { get; set; }

        [JsonPropertyName("high_risk_referred")]
        public decimal HighRiskReferred { get; set; }

        [JsonPropertyName("gmp_service_received")]
        public decimal GmpServiceReceived { get; set; }

        [JsonPropertyName("ncd_service_received")]
        public decimal NcdServiceReceived { get; set; }

        [JsonPropertyName("total_sales")]
        public decimal TotalSales { get; set; }
    }
}
