using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace HRErp.Leave.Api.Services
{
    public record EmployeeBasicDto(int Id, string EmployeeCode, string FullName, string DepartmentName);

    public class EmployeeApiClient
    {
        private readonly HttpClient _client;
        public EmployeeApiClient(HttpClient client) => _client = client;
        public async Task<EmployeeBasicDto?> GetByIdAsync(int employeeId, string bearerToken)
        {
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            var resp = await _client.GetAsync($"api/v1/employees/{employeeId}");
            if (!resp.IsSuccessStatusCode) return null;
            var envelope = await resp.Content.ReadFromJsonAsync<Envelope>();
            if (envelope?.Data is null) return null;
            return new EmployeeBasicDto(envelope.Data.Id, envelope.Data.EmployeeCode, envelope.Data.FullName, envelope.Data.DepartmentName);
        }
        private class Envelope { public EmployeeRaw? Data { get; set; } }

        private class EmployeeRaw
        {
            public int Id { get; set; }
            public string EmployeeCode { get; set; } = "";
            public string FullName { get; set; } = "";
            public string DepartmentName { get; set; } = "";
        }
    }

}
