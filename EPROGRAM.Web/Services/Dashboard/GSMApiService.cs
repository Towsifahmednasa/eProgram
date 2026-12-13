using System.Net.Http.Headers;
using System.Net.Http.Json;
using EPROGRAM.Web.Models.Dashboard;

namespace EPROGRAM.Web.Services.Dashboard
{
    public class GSMApiService
    {
        private static readonly string ClientId = Environment.GetEnvironmentVariable("EPROGRAM_GSM_CLIENT_ID") ?? "";
        private static readonly string ClientSecret = Environment.GetEnvironmentVariable("EPROGRAM_GSM_CLIENT_SECRET") ?? "";
        private static readonly HttpClient HttpClient = new()
        {
            BaseAddress = new Uri("https://gsm.smc-bd.org/api/"),
            Timeout = TimeSpan.FromSeconds(30)
        };
        private static readonly SemaphoreSlim TokenLock = new(1, 1);
        private static string? AccessToken;
        private static DateTimeOffset TokenExpiresAt;

        public async Task<List<GSMNgoSalesSummaryRow>> GetNgoSalesSummaryAsync(
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken = default)
        {
            string token = await GetAccessTokenAsync(cancellationToken);
            string url = "reports/ngo-sales-summary"
                + $"?from_date={Uri.EscapeDataString(fromDate.ToString("yyyy-MM-dd"))}"
                + $"&to_date={Uri.EscapeDataString(toDate.ToString("yyyy-MM-dd"))}";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using HttpResponseMessage response = await HttpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            GSMNgoSalesSummaryResponse? data =
                await response.Content.ReadFromJsonAsync<GSMNgoSalesSummaryResponse>(cancellationToken);

            return data?.Data ?? new List<GSMNgoSalesSummaryRow>();
        }

        public async Task<List<GSMProductVolumeRow>> GetProductVolumeAsync(
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken = default)
        {
            string token = await GetAccessTokenAsync(cancellationToken);
            string url = "reports/product-volume"
                + $"?from_date={Uri.EscapeDataString(fromDate.ToString("yyyy-MM-dd"))}"
                + $"&to_date={Uri.EscapeDataString(toDate.ToString("yyyy-MM-dd"))}";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using HttpResponseMessage response = await HttpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            GSMProductVolumeResponse? data =
                await response.Content.ReadFromJsonAsync<GSMProductVolumeResponse>(cancellationToken);

            return data?.Data ?? new List<GSMProductVolumeRow>();
        }

        public async Task<List<GSMStaffSummaryRow>> GetStaffSummaryAsync(
            CancellationToken cancellationToken = default)
        {
            string token = await GetAccessTokenAsync(cancellationToken);

            using var request = new HttpRequestMessage(HttpMethod.Get, "reports/staff-summary");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using HttpResponseMessage response = await HttpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            GSMStaffSummaryResponse? data =
                await response.Content.ReadFromJsonAsync<GSMStaffSummaryResponse>(cancellationToken);

            return data?.Data ?? new List<GSMStaffSummaryRow>();
        }

        public async Task<GSMExecutiveSummaryData> GetExecutiveSummaryAsync(
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken = default)
        {
            string token = await GetAccessTokenAsync(cancellationToken);
            string url = "reports/executive-summary"
                + $"?from_date={Uri.EscapeDataString(fromDate.ToString("yyyy-MM-dd"))}"
                + $"&to_date={Uri.EscapeDataString(toDate.ToString("yyyy-MM-dd"))}";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using HttpResponseMessage response = await HttpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            GSMExecutiveSummaryResponse? data =
                await response.Content.ReadFromJsonAsync<GSMExecutiveSummaryResponse>(cancellationToken);

            return data?.Data ?? new GSMExecutiveSummaryData();
        }

        private static async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(AccessToken) && TokenExpiresAt > DateTimeOffset.UtcNow)
            {
                return AccessToken;
            }

            await TokenLock.WaitAsync(cancellationToken);
            try
            {
                if (!string.IsNullOrWhiteSpace(AccessToken) && TokenExpiresAt > DateTimeOffset.UtcNow)
                {
                    return AccessToken;
                }

                var tokenRequest = new Dictionary<string, string>
                {
                    ["Client-Id"] = ClientId,
                    ["Client-Secret"] = ClientSecret
                };

                using HttpResponseMessage response =
                    await HttpClient.PostAsJsonAsync("token/issue", tokenRequest, cancellationToken);
                response.EnsureSuccessStatusCode();

                GSMTokenIssueResponse? tokenResponse =
                    await response.Content.ReadFromJsonAsync<GSMTokenIssueResponse>(cancellationToken);

                string token = tokenResponse?.Data?.AccessToken ?? string.Empty;
                if (string.IsNullOrWhiteSpace(token))
                {
                    throw new InvalidOperationException("GSM API token response did not include access_token.");
                }

                int expiresIn = tokenResponse?.Data?.ExpiresIn ?? 0;
                AccessToken = token;
                TokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Max(expiresIn - 60, 60));
                return AccessToken;
            }
            finally
            {
                TokenLock.Release();
            }
        }
    }
}
