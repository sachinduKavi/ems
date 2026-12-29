using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Employee.Data.Migrations;

/// <inheritdoc />
public partial class _20261229081924_employeedesignations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "employee");

        migrationBuilder.CreateTable(
            name: "Designation",
            schema: "employee",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Level = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModified = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Designation", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Employees",
            schema: "employee",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Initials = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                MaritialState = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                JoinDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ResignDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                BasicSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModified = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.Id);
                table.ForeignKey(
                    name: "FK_Employees_Designation_DesignationId",
                    column: x => x.DesignationId,
                    principalSchema: "employee",
                    principalTable: "Designation",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Employees_DesignationId",
            schema: "employee",
            table: "Employees",
            column: "DesignationId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Employees",
            schema: "employee");

        migrationBuilder.DropTable(
            name: "Designation",
            schema: "employee");
    }
}
