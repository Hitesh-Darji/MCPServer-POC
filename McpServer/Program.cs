using McpServerPOC.Services;

var builder = WebApplication.CreateBuilder(args);

// Typed HttpClient that calls the existing Employee API (no changes to that project).
builder.Services.AddHttpClient<EmployeeApiClient>(client =>
{
    var baseUrl = builder.Configuration["EmployeeApi:BaseUrl"]
        ?? throw new InvalidOperationException("EmployeeApi:BaseUrl is not configured.");
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// MCP server over remote HTTP (Streamable HTTP transport).
// Stateless = no server-side session, so multiple instances can run behind a load balancer.
builder.Services
    .AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithToolsFromAssembly();

var app = builder.Build();

// MCP endpoint that Claude / ChatGPT / MCP Inspector connect to.
app.MapMcp("/mcp");

// Simple health check for load balancers.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
