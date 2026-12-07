namespace McpServerPOC.Models;

/// <summary>
/// Employee data returned to the AI client.
/// Mirrors Employees.Api.ViewModels.EmployeeModel, but intentionally leaves out
/// sensitive fields (AdharNo) so they are never sent to an AI model.
/// </summary>
public class EmployeeModel
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public long MobileNo { get; set; }
    public string Address { get; set; } = string.Empty;
}
