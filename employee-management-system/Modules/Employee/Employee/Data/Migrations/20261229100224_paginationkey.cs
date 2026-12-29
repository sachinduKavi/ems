using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Employee.Data.Migrations;

/// <inheritdoc />
public partial class _20261229100224_paginationkey : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "PaginationKey",
            schema: "employee",
            table: "Employees",
            type: "int",
            nullable: false,
            defaultValue: 0)
            .Annotation("SqlServer:Identity", "1, 1");

        migrationBuilder.CreateIndex(
            name: "IX_Employees_PaginationKey",
            schema: "employee",
            table: "Employees",
            column: "PaginationKey",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Employees_PaginationKey",
            schema: "employee",
            table: "Employees");

        migrationBuilder.DropColumn(
            name: "PaginationKey",
            schema: "employee",
            table: "Employees");
    }
}
