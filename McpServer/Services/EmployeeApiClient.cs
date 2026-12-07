using System.Net;
using McpServerPOC.Models;

namespace McpServerPOC.Services;

/// <summary>
/// Thin HTTP client over the existing Employee API.
/// The MCP tools call this; this calls the API. All read-only (GET).
/// </summary>
public class EmployeeApiClient(HttpClient httpClient, ILogger<EmployeeApiClient> logger)
{
    public async Task<List<EmployeeModel>> GetAllAsync(CancellationToken ct)
    {
        var response = await httpClient.GetFromJsonAsync<ResponseModel<List<EmployeeModel>>>("api/Employee", ct);
        return response?.Result ?? [];
    }

    /// <returns>The employee, or null if the API returns 404.</returns>
    public async Task<EmployeeModel?> GetByIdAsync(int id, CancellationToken ct)
    {
        using var response = await httpClient.GetAsync($"api/Employee/{id}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            logger.LogInformation("Employee {EmployeeId} not found", id);
            return null;
        }

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<ResponseModel<EmployeeModel>>(ct);
        return body?.Result;
    }
}
