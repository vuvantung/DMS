using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMS.Persistence.Migrations;

/// <inheritdoc />
public partial class DecouplePositionsFromOrgHierarchy : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PositionBranches",
            columns: table => new
            {
                PositionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PositionBranches", x => new { x.PositionId, x.BranchId });
                table.ForeignKey(
                    name: "FK_PositionBranches_Branches_BranchId",
                    column: x => x.BranchId,
                    principalTable: "Branches",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PositionBranches_Positions_PositionId",
                    column: x => x.PositionId,
                    principalTable: "Positions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PositionDepartments",
            columns: table => new
            {
                PositionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PositionDepartments", x => new { x.PositionId, x.DepartmentId });
                table.ForeignKey(
                    name: "FK_PositionDepartments_Departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalTable: "Departments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PositionDepartments_Positions_PositionId",
                    column: x => x.PositionId,
                    principalTable: "Positions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.Sql(
            """
            INSERT INTO PositionDepartments (PositionId, DepartmentId)
            SELECT Id, DepartmentId
            FROM Positions
            WHERE DepartmentId IS NOT NULL;

            INSERT INTO PositionBranches (PositionId, BranchId)
            SELECT Id, BranchId
            FROM Positions
            WHERE DepartmentId IS NULL;
            """);

        migrationBuilder.AddColumn<Guid>(
            name: "CompanyId",
            table: "Positions",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.Sql(
            """
            UPDATE p
            SET CompanyId = b.CompanyId
            FROM Positions p
            INNER JOIN Branches b ON b.Id = p.BranchId;
            """);

        migrationBuilder.DropForeignKey(
            name: "FK_Positions_Branches_BranchId",
            table: "Positions");

        migrationBuilder.DropForeignKey(
            name: "FK_Positions_Departments_DepartmentId",
            table: "Positions");

        migrationBuilder.DropIndex(
            name: "IX_Positions_BranchId_Code",
            table: "Positions");

        migrationBuilder.DropIndex(
            name: "IX_Positions_BranchId_SortOrder",
            table: "Positions");

        migrationBuilder.DropIndex(
            name: "IX_Positions_DepartmentId_SortOrder",
            table: "Positions");

        migrationBuilder.DropColumn(
            name: "BranchId",
            table: "Positions");

        migrationBuilder.DropColumn(
            name: "DepartmentId",
            table: "Positions");

        migrationBuilder.AlterColumn<Guid>(
            name: "CompanyId",
            table: "Positions",
            type: "uniqueidentifier",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Positions_CompanyId_Code",
            table: "Positions",
            columns: new[] { "CompanyId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Positions_CompanyId_SortOrder",
            table: "Positions",
            columns: new[] { "CompanyId", "SortOrder" });

        migrationBuilder.CreateIndex(
            name: "IX_PositionBranches_BranchId",
            table: "PositionBranches",
            column: "BranchId");

        migrationBuilder.CreateIndex(
            name: "IX_PositionDepartments_DepartmentId",
            table: "PositionDepartments",
            column: "DepartmentId");

        migrationBuilder.AddForeignKey(
            name: "FK_Positions_Companies_CompanyId",
            table: "Positions",
            column: "CompanyId",
            principalTable: "Companies",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.InsertData(
            table: "Menus",
            columns: new[] { "Id", "Code", "CreatedAt", "CreatedBy", "FunctionGroupId", "Icon", "IsActive", "Name", "ParentMenuId", "Path", "SortOrder", "UpdatedAt", "UpdatedBy" },
            values: new object[] { new Guid("44444444-4444-4444-4444-444444444009"), "POSITIONS", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("33333333-3333-3333-3333-333333333002"), "Work", true, "Positions", null, "/positions", 2, null, null });

        migrationBuilder.InsertData(
            table: "MenuPermissions",
            columns: new[] { "Id", "CreatedAt", "CreatedBy", "MenuId", "PermissionId", "UpdatedAt", "UpdatedBy" },
            values: new object[] { new Guid("55555555-5555-5555-5555-555555555007"), new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("44444444-4444-4444-4444-444444444009"), new Guid("22222222-2222-2222-2222-000000000016"), null, null });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "MenuPermissions",
            keyColumn: "Id",
            keyValue: new Guid("55555555-5555-5555-5555-555555555007"));

        migrationBuilder.DeleteData(
            table: "Menus",
            keyColumn: "Id",
            keyValue: new Guid("44444444-4444-4444-4444-444444444009"));

        migrationBuilder.DropForeignKey(
            name: "FK_Positions_Companies_CompanyId",
            table: "Positions");

        migrationBuilder.DropIndex(
            name: "IX_Positions_CompanyId_Code",
            table: "Positions");

        migrationBuilder.DropIndex(
            name: "IX_Positions_CompanyId_SortOrder",
            table: "Positions");

        migrationBuilder.AddColumn<Guid>(
            name: "BranchId",
            table: "Positions",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "DepartmentId",
            table: "Positions",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.Sql(
            """
            UPDATE p
            SET
                DepartmentId = pd.DepartmentId,
                BranchId = d.BranchId
            FROM Positions p
            INNER JOIN PositionDepartments pd ON pd.PositionId = p.Id
            INNER JOIN Departments d ON d.Id = pd.DepartmentId;

            UPDATE p
            SET BranchId = pb.BranchId
            FROM Positions p
            INNER JOIN PositionBranches pb ON pb.PositionId = p.Id
            WHERE p.BranchId IS NULL;
            """);

        migrationBuilder.DropTable(
            name: "PositionBranches");

        migrationBuilder.DropTable(
            name: "PositionDepartments");

        migrationBuilder.DropColumn(
            name: "CompanyId",
            table: "Positions");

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

        migrationBuilder.CreateIndex(
            name: "IX_Positions_DepartmentId_SortOrder",
            table: "Positions",
            columns: new[] { "DepartmentId", "SortOrder" });

        migrationBuilder.AddForeignKey(
            name: "FK_Positions_Branches_BranchId",
            table: "Positions",
            column: "BranchId",
            principalTable: "Branches",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Positions_Departments_DepartmentId",
            table: "Positions",
            column: "DepartmentId",
            principalTable: "Departments",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}
