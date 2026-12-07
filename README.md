# 🔌 MCP Server POC - Azure Functions

## 📖 What is MCP?

**Model Context Protocol (MCP)** is an open standard that enables AI assistants to securely connect to external data sources and tools. This project implements an MCP server that exposes employee management functionality as tools that AI agents can invoke.

---

## 🏗️ Architecture

```
┌─────────────────────┐      ┌─────────────────────┐       ┌─────────────────────┐
│   AI Client         │      │   MCP Server        │       │   Employee API      │
│   (Copilot)         │────▶│   (Azure Functions) │────▶  │   (ASP.NET Core)    │
│                     │ MCP  │                     │HTTP   │                     │
└─────────────────────┘      └─────────────────────┘       └─────────────────────┘
                                     │                           │
                                     │                           ▼
                                     │                  ┌─────────────────┐
                                     │                  │   SQLite DB     │
                                     │                  └─────────────────┘
                                     ▼
                            ┌────────────────────────┐
                            │  MCP Tools             │
                            │ • get_all_employees    │
                            │ • get_employee_by_id   │
                            └────────────────────────┘


## 🚀 Features

- ✅ **MCP Server** - Azure Functions-based MCP server implementation
- ✅ **MCP Tools** - Expose API operations as discoverable tools for AI agents
- ✅ **Employee REST API** - Full CRUD operations with Swagger documentation
- ✅ **SQLite Database** - Lightweight, file-based database with seed data
- ✅ **Clean Architecture** - Repository pattern, Unit of Work, AutoMapper


## 🛠️ MCP Tools Implemented

### 1. `get_all_employees`
Fetches all employees from the database.

### 2. `get_employee_by_id`
Fetches a specific employee by their ID.


## 🏃 Getting Started

### 1. Clone the Repository

git clone https://github.com/your-username/McpServer-POC.git

### 2. Start the Employee API
cd Employee.Api
dotnet run --launch-profile https

The API will be available at:
- **Swagger UI**: https://localhost:7005/swagger
- **API Base URL**: https://localhost:7005/api/Employee


### 3. Start the MCP Server

cd McpServer
func start --port 7071


The MCP Server will expose tools at: `http://localhost:7071`

## 🔗 Connecting to AI Client (Visual Studio Copilot)
To connect your MCP server to Visual Studio Copilot:

1. Open **Visual Studio**
2. Go to **Tools** → **Options** → **GitHub Copilot** → **MCP Servers**
3. Click **Add** to add a new MCP server
4. Configure the following:
   - **Name**: `Employee MCP Server`
   - **URL**: `http://localhost:7071/runtime/webhooks/mcp/sse`
   - **Type**: `SSE`
5. Click **OK** to save
6.  Restart Visual Studio to apply the changes

#### Verifying the Connection

1. Ensure both the **Employee API** and **MCP Server** are running
2. In Visual Studio, open the **GitHub Copilot Chat** window
3. Ask Copilot to use the employee tools:
   - "Get all employees using the MCP tool"


## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.


