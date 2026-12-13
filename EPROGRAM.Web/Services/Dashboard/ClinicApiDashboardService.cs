using System.Globalization;
using System.Net.Http.Json;
using EPROGRAM.Web.Models.Dashboard;

namespace EPROGRAM.Web.Services.Dashboard
{
    public class ClinicApiDashboardService
    {
        private const string ApiBaseUrl = "https://clinic.smc-bd.org/patient/";
        private const string PharmacyApiBaseUrl = "https://pharmacy.smc-bd.org/api/";
        private static readonly HttpClient HttpClient = new()
        {
            BaseAddress = new Uri(ApiBaseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };
        private static readonly HttpClient PharmacyHttpClient = new()
        {
            BaseAddress = new Uri(PharmacyApiBaseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };

        public async Task<ClinicApiDashboardResponse> GetClinicSummaryAsync(
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken = default)
        {
            string fromApiDate = fromDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string toApiDate = toDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string apiDateRange = $"{fromApiDate}/{toApiDate}";

            Task<ClinicLabTestApiResponse?> labTask = HttpClient.GetFromJsonAsync<ClinicLabTestApiResponse>(
                $"getClinicLabTestInfo/{apiDateRange}",
                cancellationToken);
            Task<DoctorAppointmentApiResponse?> appointmentTask = HttpClient.GetFromJsonAsync<DoctorAppointmentApiResponse>(
                $"getDoctorAppointmentData/{apiDateRange}",
                cancellationToken);
            Task<PharmacyPurchaseApiResponse?> purchaseTask = PharmacyHttpClient.GetFromJsonAsync<PharmacyPurchaseApiResponse>(
                $"getPharmacyPurchaseData/{apiDateRange}",
                cancellationToken);
            Task<PharmacySalesApiResponse?> salesTask = PharmacyHttpClient.GetFromJsonAsync<PharmacySalesApiResponse>(
                $"getPharmacySalesData/{apiDateRange}",
                cancellationToken);
            Task<PharmacyCashInHandApiResponse?> cashInHandTask =
                PharmacyHttpClient.GetFromJsonAsync<PharmacyCashInHandApiResponse>(
                    $"getCashInHand?_={DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
                    cancellationToken);

            await Task.WhenAll(labTask, appointmentTask, purchaseTask, salesTask, cashInHandTask);

            ClinicLabTestApiResponse labResponse = await labTask ?? new ClinicLabTestApiResponse();
            DoctorAppointmentApiResponse appointmentResponse = await appointmentTask ?? new DoctorAppointmentApiResponse();
            PharmacyPurchaseApiResponse purchaseResponse = await purchaseTask ?? new PharmacyPurchaseApiResponse();
            PharmacySalesApiResponse salesResponse = await salesTask ?? new PharmacySalesApiResponse();
            PharmacyCashInHandApiResponse cashInHandResponse =
                await cashInHandTask ?? new PharmacyCashInHandApiResponse();
            var clinics = new Dictionary<string, ClinicApiSummary>(StringComparer.OrdinalIgnoreCase);
            var pharmacies = new Dictionary<string, PharmacyApiSummary>(StringComparer.OrdinalIgnoreCase);

            foreach (ClinicLabTestApiRow row in labResponse.ClinicLabTests)
            {
                ClinicApiSummary clinic = GetOrCreateClinic(clinics, row.ClinicName);
                clinic.LabClients += ParseInt(row.TotalClients);
                clinic.LabRevenue += ParseDecimal(row.LabTestCosting);
            }

            foreach (DoctorAppointmentApiRow row in appointmentResponse.DoctorAppointments)
            {
                ClinicApiSummary clinic = GetOrCreateClinic(clinics, row.ClinicName);
                int clients = ParseInt(row.TotalClients);
                decimal fee = ParseDecimal(row.AppointmentFee);

                clinic.HasAppointmentData = true;
                clinic.AppointmentClients += clients;
                clinic.AppointmentRevenue += fee;

                if (string.Equals(row.PatientType?.Trim(), "New", StringComparison.OrdinalIgnoreCase))
                {
                    clinic.NewClients += clients;
                }

                if (string.Equals(row.DoctorType?.Trim(), "Routine", StringComparison.OrdinalIgnoreCase))
                {
                    clinic.RoutineConsultation += fee;
                }
                else if (string.Equals(row.DoctorType?.Trim(), "Specialist", StringComparison.OrdinalIgnoreCase))
                {
                    clinic.SpecialistConsultation += fee;
                }
            }

            foreach (ClinicApiSummary clinic in clinics.Values)
            {
                clinic.TotalClients = clinic.LabClients + clinic.AppointmentClients;
                clinic.TotalRevenue = clinic.LabRevenue + clinic.AppointmentRevenue;
            }

            List<ClinicApiSummary> summaries = clinics.Values
                .OrderBy(x => x.ClinicName)
                .ToList();

            foreach (PharmacyApiRow row in purchaseResponse.Purchases)
            {
                PharmacyApiSummary pharmacy = GetOrCreatePharmacy(pharmacies, row.BusinessUnit);
                decimal purchaseCost = ParseDecimal(row.Quantity) * ParseDecimal(row.Tp);
                decimal purchaseAmount = ParseDecimal(row.Amount);

                pharmacy.ProductPurchase += purchaseAmount;
                pharmacy.SalesMargin += purchaseAmount - purchaseCost;
            }

            foreach (PharmacyApiRow row in salesResponse.Sales)
            {
                PharmacyApiSummary pharmacy = GetOrCreatePharmacy(pharmacies, row.BusinessUnit);
                pharmacy.SalesProceeds += ParseDecimal(row.Amount);
            }

            List<PharmacyApiSummary> pharmacySummaries = pharmacies.Values
                .Where(x => !string.IsNullOrWhiteSpace(x.BusinessUnit)
                    && !string.Equals(x.BusinessUnit, "string", StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.BusinessUnit)
                .ToList();

            return new ClinicApiDashboardResponse
            {
                TotalClients = summaries.Sum(x => x.TotalClients),
                TotalRevenue = summaries.Sum(x => x.TotalRevenue),
                ProductPurchase = pharmacySummaries.Sum(x => x.ProductPurchase),
                SalesProceeds = pharmacySummaries.Sum(x => x.SalesProceeds),
                SalesMargin = pharmacySummaries.Sum(x => x.SalesMargin),
                CashInHand = cashInHandResponse.CashInHandRows.Sum(x => x.CashInHand),
                Clinics = summaries,
                Pharmacies = pharmacySummaries
            };
        }

        private static ClinicApiSummary GetOrCreateClinic(
            IDictionary<string, ClinicApiSummary> clinics,
            string? clinicName)
        {
            string normalizedName = clinicName?.Trim() ?? string.Empty;
            if (!clinics.TryGetValue(normalizedName, out ClinicApiSummary? clinic))
            {
                clinic = new ClinicApiSummary { ClinicName = normalizedName };
                clinics[normalizedName] = clinic;
            }

            return clinic;
        }

        private static PharmacyApiSummary GetOrCreatePharmacy(
            IDictionary<string, PharmacyApiSummary> pharmacies,
            string? businessUnit)
        {
            string normalizedName = businessUnit?.Trim() ?? string.Empty;
            if (!pharmacies.TryGetValue(normalizedName, out PharmacyApiSummary? pharmacy))
            {
                pharmacy = new PharmacyApiSummary { BusinessUnit = normalizedName };
                pharmacies[normalizedName] = pharmacy;
            }

            return pharmacy;
        }

        private static int ParseInt(string? value)
        {
            return int.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out int parsed)
                ? parsed
                : 0;
        }

        private static decimal ParseDecimal(string? value)
        {
            return decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsed)
                ? parsed
                : 0m;
        }
    }
}
