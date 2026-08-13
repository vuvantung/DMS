using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMS.Persistence.Migrations;

/// <inheritdoc />
public partial class AllowBranchLevelPositions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Positions_DepartmentId_Code",
            table: "Positions");

        migrationBuilder.AlterColumn<Guid>(
            name: "DepartmentId",
            table: "Users",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        migrationBuilder.AlterColumn<Guid>(
            name: "DepartmentId",
            table: "Positions",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        migrationBuilder.AddColumn<Guid>(
            name: "BranchId",
            table: "Positions",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.Sql(
            """
            UPDATE p
            SET BranchId = d.BranchId
            FROM Positions p
            INNER JOIN Departments d ON d.Id = p.DepartmentId;
            """);

        migrationBuilder.AlterColumn<Guid>(
            name: "BranchId",
            table: "Positions",
            type: "uniqueidentifier",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Positions_BranchId_Code",
            table: "Positions",
            columns: new[] { "BranchId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Positions_BranchId_SortOrder",
            table: "Positions",
            columns: new[] { "BranchId", "SortOrder" });

        migrationBuilder.AddForeignKey(
            name: "FK_Positions_Branches_BranchId",
            table: "Positions",
            column: "BranchId",
            principalTable: "Branches",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Positions_Branches_BranchId",
            table: "Positions");

        migrationBuilder.DropIndex(
            name: "IX_Positions_BranchId_Code",
            table: "Positions");

        migrationBuilder.DropIndex(
            name: "IX_Positions_BranchId_SortOrder",
            table: "Positions");

        migrationBuilder.Sql(
            """
            DELETE FROM Positions WHERE DepartmentId IS NULL;
            """);

        migrationBuilder.DropColumn(
            name: "BranchId",
            table: "Positions");

        migrationBuilder.AlterColumn<Guid>(
            name: "DepartmentId",
            table: "Users",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "DepartmentId",
            table: "Positions",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Positions_DepartmentId_Code",
            table: "Positions",
            columns: new[] { "DepartmentId", "Code" },
            unique: true);
    }
}
