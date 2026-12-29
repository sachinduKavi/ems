using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Employee.Data.Migrations;

/// <inheritdoc />
public partial class _20261229082328_allownullid : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Employees_Designation_DesignationId",
            schema: "employee",
            table: "Employees");

        migrationBuilder.AlterColumn<Guid>(
            name: "DesignationId",
            schema: "employee",
            table: "Employees",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        migrationBuilder.AddForeignKey(
            name: "FK_Employees_Designation_DesignationId",
            schema: "employee",
            table: "Employees",
            column: "DesignationId",
            principalSchema: "employee",
            principalTable: "Designation",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Employees_Designation_DesignationId",
            schema: "employee",
            table: "Employees");

        migrationBuilder.AlterColumn<Guid>(
            name: "DesignationId",
            schema: "employee",
            table: "Employees",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Employees_Designation_DesignationId",
            schema: "employee",
            table: "Employees",
            column: "DesignationId",
            principalSchema: "employee",
            principalTable: "Designation",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
