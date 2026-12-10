using GLMS.Web.Models;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GLMS.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            Converters = { new JsonStringEnumConverter() },
            PropertyNameCaseInsensitive = true
        };

        public ApiService(HttpClient http)
        {
            _http = http;
        }

        // ── Clients ──────────────────────────────────────────
        public async Task<List<Client>> GetClientsAsync()
            => await _http.GetFromJsonAsync<List<Client>>("/api/clients", _jsonOptions) ?? new();

        public async Task<Client?> GetClientAsync(int id)
            => await _http.GetFromJsonAsync<Client>($"/api/clients/{id}", _jsonOptions);

        public async Task CreateClientAsync(Client client)
            => await _http.PostAsJsonAsync("/api/clients", client);

        // ── Contracts ────────────────────────────────────────
        public async Task<List<Contract>> GetContractsAsync(string? status = null, string? region = null)
        {
            var url = "/api/contracts";
            var query = new List<string>();
            if (!string.IsNullOrEmpty(status)) query.Add($"status={status}");
            if (!string.IsNullOrEmpty(region)) query.Add($"region={region}");
            if (query.Any()) url += "?" + string.Join("&", query);
            return await _http.GetFromJsonAsync<List<Contract>>(url, _jsonOptions) ?? new();
        }

        public async Task<Contract?> GetContractAsync(int id)
            => await _http.GetFromJsonAsync<Contract>($"/api/contracts/{id}", _jsonOptions);

        public async Task<Contract?> GetContractByIdAsync(int id)
            => await GetContractAsync(id);

        public async Task CreateContractAsync(Contract contract)
            => await _http.PostAsJsonAsync("/api/contracts", contract);

        public async Task UpdateContractStatusAsync(int id, string status)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(status),
                Encoding.UTF8,
                "application/json");
            await _http.PatchAsync($"/api/contracts/{id}/status", content);
        }

        // ── Service Requests ─────────────────────────────────
        public async Task<List<ServiceRequest>> GetServiceRequestsAsync(int? contractId = null)
        {
            var url = contractId.HasValue
                ? $"/api/servicerequests?contractId={contractId}"
                : "/api/servicerequests";
            return await _http.GetFromJsonAsync<List<ServiceRequest>>(url, _jsonOptions) ?? new();
        }

        public async Task<HttpResponseMessage> CreateServiceRequestAsync(object request)
            => await _http.PostAsJsonAsync("/api/servicerequests", request);
    }
}