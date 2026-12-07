using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;

namespace McpServerPOC.McpTools;

public class GetAllEmployeesMcpTool {
  private static readonly HttpClient _httpClient = new HttpClient();

  [Function("GetAllEmployeesMcpTool")]
  public async Task<IActionResult> Run(
    [McpToolTrigger(McpToolDefinitions.GetAllEmployeesTool.Name, McpToolDefinitions.GetAllEmployeesTool.Description)]
    ToolInvocationContext context) {
    
    var response = await _httpClient.GetStringAsync("https://localhost:7005/api/Employee");
    return new OkObjectResult(response);
  }
}

