using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Employee.Data.Migrations;

/// <inheritdoc />
public partial class _20261229090952_desingation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Employees_Designation_DesignationId",
            schema: "employee",
            table: "Employees");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Designation",
            schema: "employee",
            table: "Designation");

        migrationBuilder.RenameTable(
            name: "Designation",
            schema: "employee",
            newName: "Designations",
            newSchema: "employee");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Designations",
            schema: "employee",
            table: "Designations",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Employees_Designations_DesignationId",
            schema: "employee",
            table: "Employees",
            column: "DesignationId",
            principalSchema: "employee",
            principalTable: "Designations",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Employees_Designations_DesignationId",
            schema: "employee",
            table: "Employees");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Designations",
            schema: "employee",
            table: "Designations");

        migrationBuilder.RenameTable(
            name: "Designations",
            schema: "employee",
            newName: "Designation",
            newSchema: "employee");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Designation",
            schema: "employee",
            table: "Designation",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Employees_Designation_DesignationId",
            schema: "employee",
            table: "Employees",
            column: "DesignationId",
            principalSchema: "employee",
            principalTable: "Designation",
            principalColumn: "Id");
    }
}
