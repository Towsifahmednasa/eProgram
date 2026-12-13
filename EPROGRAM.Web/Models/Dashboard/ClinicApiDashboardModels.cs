using System.Text.Json.Serialization;

namespace EPROGRAM.Web.Models.Dashboard
{
    public class ClinicLabTestApiResponse
    {
        [JsonPropertyName("clinic_lab_test")]
        public List<ClinicLabTestApiRow> ClinicLabTests { get; set; } = new();
    }

    public class ClinicLabTestApiRow
    {
        [JsonPropertyName("Clinic_Name")]
        public string ClinicName { get; set; } = string.Empty;

        [JsonPropertyName("Total_Clients")]
        public string TotalClients { get; set; } = "0";

        [JsonPropertyName("Lab_Test_Costing")]
        public string LabTestCosting { get; set; } = "0";
    }

    public class DoctorAppointmentApiResponse
    {
        [JsonPropertyName("doctor_appointment_data")]
        public List<DoctorAppointmentApiRow> DoctorAppointments { get; set; } = new();
    }

    public class DoctorAppointmentApiRow
    {
        [JsonPropertyName("Clinic_Name")]
        public string ClinicName { get; set; } = string.Empty;

        [JsonPropertyName("Total_Clients")]
        public string TotalClients { get; set; } = "0";

        [JsonPropertyName("Patient_Type")]
        public string PatientType { get; set; } = string.Empty;

        [JsonPropertyName("Appointment_Fee")]
        public string AppointmentFee { get; set; } = "0";

        [JsonPropertyName("Doctor_Type")]
        public string DoctorType { get; set; } = string.Empty;
    }

    public class PharmacyPurchaseApiResponse
    {
        [JsonPropertyName("purchase")]
        public List<PharmacyApiRow> Purchases { get; set; } = new();
    }

    public class PharmacySalesApiResponse
    {
        [JsonPropertyName("sale")]
        public List<PharmacyApiRow> Sales { get; set; } = new();
    }

    public class PharmacyCashInHandApiResponse
    {
        [JsonPropertyName("cash_in_hand")]
        public List<PharmacyCashInHandApiRow> CashInHandRows { get; set; } = new();
    }

    public class PharmacyCashInHandApiRow
    {
        [JsonPropertyName("pharmacy")]
        public string Pharmacy { get; set; } = string.Empty;

        [JsonPropertyName("cash_in_hand")]
        public decimal CashInHand { get; set; }
    }

    public class PharmacyApiRow
    {
        [JsonPropertyName("business_unit")]
        public string BusinessUnit { get; set; } = string.Empty;

        [JsonPropertyName("amount")]
        public string Amount { get; set; } = "0";

        [JsonPropertyName("quantity")]
        public string Quantity { get; set; } = "0";

        [JsonPropertyName("tp")]
        public string Tp { get; set; } = "0";
    }

    public class ClinicApiDashboardResponse
    {
        public int TotalClients { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal ProductPurchase { get; set; }
        public decimal SalesProceeds { get; set; }
        public decimal SalesMargin { get; set; }
        public decimal CashInHand { get; set; }
        public List<ClinicApiSummary> Clinics { get; set; } = new();
        public List<PharmacyApiSummary> Pharmacies { get; set; } = new();
    }

    public class ClinicApiSummary
    {
        public string ClinicName { get; set; } = string.Empty;
        public bool HasAppointmentData { get; set; }
        public int LabClients { get; set; }
        public int AppointmentClients { get; set; }
        public int TotalClients { get; set; }
        public int NewClients { get; set; }
        public decimal LabRevenue { get; set; }
        public decimal AppointmentRevenue { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal RoutineConsultation { get; set; }
        public decimal SpecialistConsultation { get; set; }
    }

    public class PharmacyApiSummary
    {
        public string BusinessUnit { get; set; } = string.Empty;
        public decimal ProductPurchase { get; set; }
        public decimal SalesProceeds { get; set; }
        public decimal SalesMargin { get; set; }
    }
}
