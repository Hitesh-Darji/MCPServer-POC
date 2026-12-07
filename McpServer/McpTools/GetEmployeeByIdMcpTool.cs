using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;

namespace McpServerPOC.McpTools;

public class GetEmployeeByIdMcpTool
{
  private static readonly HttpClient _httpClient = new HttpClient();

  [Function("GetEmployeeByIdMcpTool")]
  public async Task<IActionResult> Run(
    [McpToolTrigger(McpToolDefinitions.GetEmployeeByIdTool.Name, McpToolDefinitions.GetEmployeeByIdTool.Description)]
    ToolInvocationContext context,
    [McpToolProperty(McpToolDefinitions.GetEmployeeByIdTool.Param.Name, McpToolDefinitions.DataTypes.Number, McpToolDefinitions.GetEmployeeByIdTool.Param.Description)]
    int id) {
    
    var response = await _httpClient.GetStringAsync($"https://localhost:7005/api/Employee/{id}");
    return new OkObjectResult(response);
  }
}

