using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOrgSortOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "Positions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "Departments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "Branches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("""
                WITH OrderedBranches AS (
                    SELECT Id, ROW_NUMBER() OVER (PARTITION BY CompanyId ORDER BY CreatedAt, Code) AS Rn
                    FROM Branches
                )
                UPDATE b SET SortOrder = o.Rn
                FROM Branches b
                INNER JOIN OrderedBranches o ON b.Id = o.Id;

                WITH OrderedDepartments AS (
                    SELECT Id, ROW_NUMBER() OVER (PARTITION BY BranchId ORDER BY CreatedAt, Code) AS Rn
                    FROM Departments
                )
                UPDATE d SET SortOrder = o.Rn
                FROM Departments d
                INNER JOIN OrderedDepartments o ON d.Id = o.Id;

                WITH OrderedPositions AS (
                    SELECT Id, ROW_NUMBER() OVER (PARTITION BY DepartmentId ORDER BY CreatedAt, Code) AS Rn
                    FROM Positions
                )
                UPDATE p SET SortOrder = o.Rn
                FROM Positions p
                INNER JOIN OrderedPositions o ON p.Id = o.Id;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Positions_DepartmentId_SortOrder",
                table: "Positions",
                columns: new[] { "DepartmentId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_Departments_BranchId_SortOrder",
                table: "Departments",
                columns: new[] { "BranchId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_Branches_CompanyId_SortOrder",
                table: "Branches",
                columns: new[] { "CompanyId", "SortOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Positions_DepartmentId_SortOrder",
                table: "Positions");

            migrationBuilder.DropIndex(
                name: "IX_Departments_BranchId_SortOrder",
                table: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_Branches_CompanyId_SortOrder",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "Positions");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "Branches");
        }
    }
}
