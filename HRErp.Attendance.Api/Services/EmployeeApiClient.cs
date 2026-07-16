using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace HRErp.Attendance.Api.Services
{
    public record EmployeeShiftDto(int Id, string FullName, string DepartmentName, TimeSpan ShiftStartTime, TimeSpan ShiftEndTime);

    public class EmployeeApiClient
    {
        private readonly HttpClient _client;

        public EmployeeApiClient(HttpClient client) => _client = client;

        public async Task<EmployeeShiftDto?> GetByIdAsync(int employeeId, string bearerToken)
        {
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            var resp = await _client.GetAsync($"api/v1/employees/{employeeId}");
            if (!resp.IsSuccessStatusCode) return null;
            var envelope = await resp.Content.ReadFromJsonAsync<Envelope>();
            if (envelope?.Data is null) return null;
            var d = envelope.Data;
            return new EmployeeShiftDto(d.Id, d.FullName, d.DepartmentName, d.ShiftStartTime, d.ShiftEndTime);
        }

        public async Task<List<EmployeeShiftDto>> GetAllAsync(string bearerToken)
        {
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            var resp = await _client.GetAsync("api/v1/employees");
            if (!resp.IsSuccessStatusCode) return new();
            var envelope = await resp.Content.ReadFromJsonAsync<ListEnvelope>();
            return envelope?.Data?.Select(d => new EmployeeShiftDto(d.Id, d.FullName, d.DepartmentName,
            d.ShiftStartTime, d.ShiftEndTime)).ToList() ?? new();
        }

        private class Envelope { public EmployeeRaw? Data { get; set; } }

        private class ListEnvelope { public List<EmployeeRaw>? Data { get; set; } }

        private class EmployeeRaw
        {
            public int Id { get; set; }
            public string FullName { get; set; } = "";
            public string DepartmentName { get; set; } = "";
            public TimeSpan ShiftStartTime { get; set; }
            public TimeSpan ShiftEndTime { get; set; }
        }
    }

}
