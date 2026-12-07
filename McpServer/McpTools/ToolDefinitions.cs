using System;

namespace McpServerPOC.McpTools;

public static class McpToolDefinitions {
  
  public static class GetAllEmployeesTool
  {
    public const string Name = "get_all_employees";
    public const string Description = "Fetch all employees";
  }

  public static class GetEmployeeByIdTool
  {
    public const string Name = "get_employee_by_id";
    public const string Description = "Fetch employee by ID";

    public static class Param {
      public const string Name = "id";
      public const string Description = "The employee ID to fetch";
    }
  }

  public static class DataTypes {
    public const string Number = "number";
    public const string String = "string";
  }
}
