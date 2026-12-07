using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Employees.Api.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    MobileNo = table.Column<long>(type: "INTEGER", nullable: false),
                    AdharNo = table.Column<long>(type: "INTEGER", nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmployeeId);
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "Address", "AdharNo", "Email", "FirstName", "IsDeleted", "LastName", "MobileNo" },
                values: new object[,]
                {
                    { 1, "New Delhi, India", 123456789012L, "rahul.sharma@example.com", "Rahul", false, "Sharma", 9876543210L },
                    { 2, "Ahmedabad, Gujarat", 234567890123L, "sneha.patel@example.com", "Sneha", false, "Patel", 9123456780L },
                    { 3, "Lucknow, Uttar Pradesh", 345678901234L, "amit.verma@example.com", "Amit", false, "Verma", 9988776655L }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_AdharNo",
                table: "Employees",
                column: "AdharNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_MobileNo",
                table: "Employees",
                column: "MobileNo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");
        }
    }
}
