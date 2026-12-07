using System.ComponentModel;
using McpServerPOC.Models;
using McpServerPOC.Services;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace McpServerPOC.Tools;

/// <summary>
/// Read-only MCP tools exposed to AI clients.
/// The [Description] text is what the AI reads to decide when and how to call each tool.
/// </summary>
[McpServerToolType]
public class EmployeeTools(EmployeeApiClient api)
{
    [McpServerTool(Name = "get_all_employees", ReadOnly = true, Idempotent = true, Destructive = false)]
    [Description("Fetch all employees. Returns id, name, email, mobile number and address for each employee.")]
    public Task<List<EmployeeModel>> GetAllEmployees(CancellationToken ct) =>
        api.GetAllAsync(ct);

    [McpServerTool(Name = "get_employee_by_id", ReadOnly = true, Idempotent = true, Destructive = false)]
    [Description("Fetch a single employee by their numeric ID.")]
    public async Task<EmployeeModel> GetEmployeeById(
        [Description("The employee ID to fetch")] int id,
        CancellationToken ct)
    {
        // McpException messages are returned to the AI as a tool error it can explain to the user.
        return await api.GetByIdAsync(id, ct)
            ?? throw new McpException($"Employee with ID {id} was not found.");
    }
}
